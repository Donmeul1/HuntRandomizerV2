using HuntRandomizer.Models;

namespace HuntRandomizer.ViewModels.Weapons
{
    public class WeaponIndexViewModel
    {
        public WeaponIndexViewModel(List<Weapon> weapons)
        {
            Weapons = weapons;
        }

        public List<Weapon>? Weapons { get; set; }

        public bool HasWeapons => Weapons.Count > 0;
    }
}