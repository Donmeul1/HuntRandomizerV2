using Microsoft.AspNetCore.Mvc;
using HuntRandomizer.Data;
using HuntRandomizer.Models;
using HuntRandomizer.Models.Records;
using HuntRandomizer.Models.Enums;
using HuntRandomizer.ViewModels.Weapons;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace HuntRandomizer.Controllers
{
    public class WeaponsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WeaponsController> _logger;

        public WeaponsController(ApplicationDbContext db, ILogger<WeaponsController> logger) 
        {
            this._context = db;
            this._logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? weaponFamilyFilter = null)
        {
            List<WeaponFamily> families = await _context.WeaponFamilies.OrderBy(wf => wf.Name).ToListAsync();

            var query = _context.Weapons.Include(w => w.WeaponFamily).AsQueryable();

            if (weaponFamilyFilter.HasValue)
            {
                query = query.Where(w => w.WeaponFamilyId == weaponFamilyFilter.Value);
            }

            List<Weapon> weapons = await query.OrderBy(w => w.WeaponFamily.Name).ThenBy(w => w.Name).ToListAsync();


            return View(new WeaponIndexViewModel(weapons, families));
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View(new CreateWeaponViewModel(await _context.WeaponFamilies.ToListAsync()));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        //[Authorize]
        public async Task<IActionResult> Create(CreateWeaponViewModel model)
        {
            if(!ModelState.IsValid)
            {
                model.WeaponFamilies = await GetWeaponFamilies();

                return View(model);
            }

            model.Name = model.Name!.Trim();
            model.Description = model.Description!.Trim();

            if(await _context.Weapons.AnyAsync(w => w.Name == model.Name!))
            {
                ModelState.AddModelError(nameof(model.Name), "A weapon with that name already exists in the database.");
                model.WeaponFamilies = await GetWeaponFamilies();
                return View(model);
            }

            var weaponFamily = await _context.WeaponFamilies.FindAsync(model.WeaponFamilyId!.Value);
            if(weaponFamily == null)
            {
                ModelState.AddModelError(nameof(model.WeaponFamilyId), "Selected weapon family does not currently exist.");
                model.WeaponFamilies = await GetWeaponFamilies();
                return View(model);
            }

            ItemInfo itemInfo = new ItemInfo(model.Name!, model.Description!, model.Price!.Value, model.BloodlineUnlockLevel!.Value);

            WeaponStats weaponStats = new WeaponStats(
                damage: model.Damage!.Value,
                dropRange: model.DropRange!.Value,
                rateOfFire: model.RateOfFire!.Value,
                cycleTime: model.CycleTime!.Value,
                spread: model.Spread!.Value,
                sway: model.Sway!.Value,
                recoil: model.Recoil!.Value,
                reloadSpeed: model.ReloadSpeed!.Value,
                muzzleVelocity: model.MuzzleVelocity!.Value
            );

            AmmoCapacity ammoCapacity = new AmmoCapacity(
                defaultCapacity: model.DefaultCapacity!.Value,
                maxCapacity: model.MaxCapacity!.Value,
                spareRounds: model.SpareRounds!.Value
            );

            MeleeInfo meleeInfo = new MeleeInfo(
                MeleeDamageLight: model.MeleeDamageLight!.Value,
                MeleeTypeLight: model.MeleeTypeLight!.Value,
                MeleeDamageHeavy: model.MeleeDamageHeavy!.Value,
                MeleeTypeHeavy: model.MeleeTypeHeavy!.Value
            );

            StaminaCost staminaCost = new StaminaCost(StaminaCostLight: model.StaminaCostLight!.Value, StaminaCostHeavy: model.StaminaCostHeavy!.Value);
            
            WeaponInfo weaponInfo = new WeaponInfo(weaponStats, model.Size!.Value, model.AmmoClass!.Value, ammoCapacity);

            Weapon weapon = new Weapon(weaponInfo, weaponFamily, itemInfo, meleeInfo, staminaCost, model.IsScarce, model.CanDualwield);

            _context.Weapons.Add(weapon);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch(DbUpdateException ex)
            {
                _logger.LogError(ex, "An error occured while adding a weapon to the database.");

                ModelState.AddModelError(string.Empty, "An error occured while adding the weapon to the database. Please try again.");
                model.WeaponFamilies = await GetWeaponFamilies();

                return View(model);
            }

            TempData["SuccessMessage"] = $"Weapon {model.Name} was successfully added to the database!";
            return RedirectToAction(nameof(Index));
        }


        private async Task<List<WeaponFamily>> GetWeaponFamilies()
        {
            return await _context.WeaponFamilies.OrderBy(wf => wf.Name).ToListAsync();
        }

        private Weapon GetDummyData()
        {
            Weapon weapon = new Weapon(
                new WeaponInfo(
                    new WeaponStats(
                        damage: 128,
                        dropRange: 115,
                        rateOfFire: 24,
                        cycleTime: 1.3f,
                        spread: 27.5f,
                        sway: 77,
                        recoil: 11,
                        reloadSpeed: 11,
                        muzzleVelocity: 440
                        ),
                    SlotSize.Size4,
                    AmmoClass.Long,
                    new AmmoCapacity(
                        defaultCapacity: 6,
                        maxCapacity: 7,
                        spareRounds: 10
                        )
                    ),
                    _context.WeaponFamilies.FirstOrDefault(wf => wf.Name == "Mako 1895"),
                    new ItemInfo(
                        "Mako 1895",
                        "Mako 1895 high powered rifle.",
                        360,
                        0
                        ),
                    new MeleeInfo(
                        MeleeDamageLight: 27,
                        MeleeDamageHeavy: 54,
                        MeleeTypeLight: MeleeType.Blunt,
                        MeleeTypeHeavy: MeleeType.Blunt
                        ),
                    new StaminaCost(
                        StaminaCostLight: 25,
                        StaminaCostHeavy: 25
                        ),
                    false,
                    false
                    );

            weapon.AddAmmoOption(AmmoAvailability.Default, new AmmoType("Default Long", "Default long ammo."));

            return weapon;
        }
    }
}