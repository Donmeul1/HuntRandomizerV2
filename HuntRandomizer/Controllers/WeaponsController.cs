using Microsoft.AspNetCore.Mvc;
using HuntRandomizer.Data;
using HuntRandomizer.Models;
using HuntRandomizer.Models.Records;
using HuntRandomizer.Models.Enums;
using HuntRandomizer.ViewModels.Weapons;
using Microsoft.EntityFrameworkCore;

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
        public async Task<IActionResult> Create(CreateWeaponViewModel model)
        {
            return RedirectToAction(nameof(Index));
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
                        )
                    );

            weapon.AddAmmoOption(AmmoAvailability.Default, new AmmoType("Default Long", "Default long ammo."));

            return weapon;
        }
    }
}