using HuntRandomizer.Models;
using HuntRandomizer.Models.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace HuntRandomizer.ViewModels.Weapons
{
    public class CreateWeaponViewModel : IValidatableObject
    {
        public CreateWeaponViewModel() { } //Required for MVC modelbinding. 
        public CreateWeaponViewModel(List<WeaponFamily> weaponFamilies)
        {
            this.WeaponFamilies = weaponFamilies;
        }

        [BindNever]
        [ValidateNever]
        public List<WeaponFamily> WeaponFamilies { get; set; }

        [Required]
        [Display(Name = "Weapon Family")]
        public int? WeaponFamilyId { get; set; }

        [Required]
        [MaxLength(250, ErrorMessage = "Name is too long.")]
        public string? Name { get; set; }

        [Required]
        [MaxLength(1000, ErrorMessage = "Description is too long.")]
        public string? Description { get; set; }

        [Required]
        [Range(0, 1500, ErrorMessage = "Price must be between 0 and 1500.")]
        public int? Price { get; set; }

        [Required]
        [Display(Name = "Bloodline unlock level")]
        [Range(1, 100, ErrorMessage = "Bloodline level must be between 0 and 100.")]
        public byte? BloodlineUnlockLevel { get; set; } = 1;

        [Required]
        [EnumDataType(typeof(SlotSize))]
        [Display(Name = "Slot size")]
        public SlotSize? Size { get; set; }

        [Required]
        [EnumDataType(typeof(AmmoClass))]
        [Display(Name = "Ammo class")]
        public AmmoClass? AmmoClass { get; set; }

        [Required]
        [Display(Name = "Default capacity")]
        [Range(1, 50, ErrorMessage = "Default capacity must be between 1 and 50.")]
        public int? DefaultCapacity { get; set; }

        [Required]
        [Display(Name = "Maximum capacity")]
        [Range(1, 50, ErrorMessage = "Maximum capacity must be between 1 and 50.")]
        public int? MaxCapacity { get; set; }

        [Required]
        [Display(Name = "Spare rounds")]
        [Range(1, 50, ErrorMessage = "Spare rounds must be between 1 and 50.")]
        public int? SpareRounds { get; set; }

        [Required]
        [Range(0, 1000, ErrorMessage = "Damage must be between 0 and 1000.")]
        public int? Damage { get; set; }

        [Required]
        [Display(Name = "Drop range")]
        [Range(0, 150, ErrorMessage = "Drop range must be between 0 and 150.")]
        public int? DropRange { get; set; }

        [Required]
        [Display(Name = "Rate of fire (shots/min)")]
        [Range(0, 100, ErrorMessage = "Rate of fire must be between 0 and 100.")]
        public int? RateOfFire { get; set; }

        [Required]
        [Display(Name = "Cycle time")]
        [Range(0.1, 20, ErrorMessage = "Cycle time must be between 0.1 and 20.")]
        public double? CycleTime { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Spread must be between 1 and 100.")]
        public float? Spread { get; set; }

        [Required]
        [Range(1, 200, ErrorMessage = "Sway must be between 1 and 200.")]
        public float? Sway { get; set; }

        [Required]
        [Range(0, 50, ErrorMessage = "Recoil must be between 0 and 50.")]
        public float? Recoil { get; set; }

        [Required]
        [Display(Name = "Reload speed")]
        [Range(0, 30, ErrorMessage = "Reload speed must be between 0 and 30.")]
        public float? ReloadSpeed { get; set; }

        [Required]
        [Display(Name = "Muzzle velocity")]
        [Range(0, 900, ErrorMessage = "Muzzle velocity must be between 0 and 900.")]
        public int? MuzzleVelocity { get; set; }

        [Required]
        [Display(Name = "Melee damage")]
        [Range(0, 250, ErrorMessage = "Light melee damage must be between 0 and 250.")]
        public int? MeleeDamageLight { get; set; }

        [Required(ErrorMessage = "Please make a selection.")]
        [Display(Name = "Melee type")]
        [EnumDataType(typeof(MeleeType))]
        public MeleeType? MeleeTypeLight { get; set; }

        [Required]
        [Display(Name = "Melee damage")]
        [Range(0, 500, ErrorMessage = "Heavy melee damage must be between 0 and 500.")]
        public int? MeleeDamageHeavy { get; set; } 

        [Required(ErrorMessage = "Please make a selection.")]
        [Display(Name = "Melee type")]
        [EnumDataType(typeof(MeleeType))]
        public MeleeType? MeleeTypeHeavy { get; set; }

        [Required]
        [Display(Name = "Stamina cost")]
        [Range(0, 100, ErrorMessage = "Light stamina cost must be between 0 and 100.")]
        public int? StaminaCostLight { get; set; }

        [Required]
        [Display(Name = "Stamina cost")]
        [Range(0, 100, ErrorMessage = "Heavy stamina cost must be between 0 and 100.")]
        public int? StaminaCostHeavy { get; set; }

        [DefaultValue(false)]
        [Display(Name = "Is scarce")]
        public bool IsScarce { get; set; } = false;

        [DefaultValue(false)]
        [Display(Name = "Can be dual wielded")]
        public bool CanDualwield { get; set; } = false;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if(MaxCapacity < DefaultCapacity)
            {
                yield return new ValidationResult("Maximum capacity cannot be higher than default capacity.", new[] { nameof(MaxCapacity) } );
            }
        }
    }
}
