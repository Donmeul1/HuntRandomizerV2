using HuntRandomizer.Models;
using HuntRandomizer.Models.Records;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HuntRandomizer.ViewModels.Weapons
{
    public class CreateWeaponViewModel
    {
        public CreateWeaponViewModel() { } //Required for MVC modelbinding. 
        public CreateWeaponViewModel(List<WeaponFamily> weaponFamilies)
        {
            this.WeaponFamilies = weaponFamilies;
        }

        public List<WeaponFamily> WeaponFamilies { get; set; }

        [Required]
        public int? WeaponFamilyId { get; set; }

        [Required]
        [MaxLength(250)]
        public string? Name { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Range(0, 1500)]
        public int? Price { get; set; }

        [Required]
        [Range(0, 100)]
        public byte BloodlineUnlockLevel { get; set; } = 0;

        [Required]
        public SlotSize? Size { get; set; }

        [Required]
        public AmmoClass? AmmoClass { get; set; }

        [Required]
        [Range(0, 40)]
        public int DefaultCapacity { get; set; } = 1;

        [Required]
        [Range(0, 20)]
        public int MaxCapacity { get; set; }

        [Required]
        [Range(1, 40)]
        public int SpareRounds { get; set; }

        [Required]
        [Range(0, 400)]
        public int Damage { get; set; }

        [Required]
        [Range(0, 150)]
        public int DropRange { get; set; }

        [Required]
        [Range(0, 50)]
        public int RateOfFire { get; set; }

        [Required]
        public double CycleTime { get; set; }

        [Required]
        public float Spread { get; set; }

        [Required]
        public float Sway { get; set; }

        [Required]
        [Range(0, 50)]
        public float Recoil { get; set; }

        [Required]
        [Range(0, 30)]
        public float ReloadSpeed { get; set; }

        [Required]
        [Range(0, 900)]
        public int MuzzleVelocity { get; set; }

        [Required]
        [Range(0, 400)]
        public int MeleeDamageLight { get; set; }

        [Required(ErrorMessage = "Please make a selection.")]
        public MeleeType? MeleeTypeLight { get; set; }

        [Required]
        [Range(0, 400)]
        public int MeleeDamageHeavy { get; set; }

        [Required(ErrorMessage = "Please make a selection.")]
        public MeleeType? MeleeTypeHeavy { get; set; }

        [Required]
        [Range(0, 100)]
        public int StaminaCostLight { get; set; }

        [Required]
        [Range(0, 100)]
        public int StaminaCostHeacy { get; set; }

        [DefaultValue(false)]
        public bool IsScarce { get; set; } = false;

        [DefaultValue(false)]
        public bool CanDualwield { get; set; } = false;
    }
}
