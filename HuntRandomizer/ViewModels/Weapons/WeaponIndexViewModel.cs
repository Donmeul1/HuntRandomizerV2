using HuntRandomizer.Models;

namespace HuntRandomizer.ViewModels.Weapons
{
    public class WeaponIndexViewModel
    {
        public WeaponIndexViewModel() { }

        public WeaponIndexViewModel(List<Weapon> weapons, List<WeaponFamily> weaponFamilies)
        {
            Weapons = weapons;
            WeaponFamilies = weaponFamilies;
        }

        public List<Weapon>? Weapons { get; set; }

        public List<WeaponFamily> WeaponFamilies { get; set; }

        public bool HasWeapons => Weapons.Count > 0;
    }
}