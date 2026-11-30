using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HuntRandomizer.Data;
using HuntRandomizer.Models;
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


        public async Task<IActionResult> Index()
        {
            List<Weapon> Weapons = _context.Weapons.ToList<Weapon>();
            return View(new WeaponIndexViewModel(Weapons));
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateWeaponViewModel viewModel)
        {
            return RedirectToAction(nameof(Index));
        }
    }
}