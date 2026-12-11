using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HuntRandomizer.Data;
using HuntRandomizer.ViewModels.Weapons;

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
        public async Task<IActionResult> Index()
        {
            return View(new WeaponIndexViewModel(await _context.Weapons.ToListAsync()));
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
    }
}