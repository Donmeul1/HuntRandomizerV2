using HuntRandomizer.Models.Records;
using HuntRandomizer.Models.Enums;

namespace HuntRandomizer.Models
{
    public class Weapon : ItemBase
    {
        protected Weapon() { AmmoOptions = new List<AmmoOption>(); }

        public Weapon(WeaponInfo weaponInfo, WeaponFamily weaponFamily, ItemInfo itemInfo, MeleeInfo meleeInfo, StaminaCost staminaInfo, bool isScarce, bool canDualWield) 
            : base(itemInfo, meleeInfo, ItemType.Weapon, staminaInfo)
        {
            ArgumentNullException.ThrowIfNull(weaponInfo, nameof(weaponInfo));
            ArgumentNullException.ThrowIfNull(weaponFamily, nameof(weaponFamily));

            Stats = weaponInfo.Stats;
            SlotSize = weaponInfo.SlotSize;
            AmmoClass = weaponInfo.AmmoClass;
            AmmoCapacity = weaponInfo.Capacity;  
            WeaponFamily = weaponFamily;
            IsScarce = isScarce;
            CanDualwield = canDualWield;

            AmmoOptions = new List<AmmoOption>();
        }

        public int WeaponFamilyId { get; protected set; }

        public WeaponFamily WeaponFamily { get; protected set; } = null!; 

        public WeaponStats Stats { get; protected set; } = null!;

        public SlotSize SlotSize { get; protected set; }

        public AmmoClass AmmoClass { get; protected set; }

        public AmmoCapacity AmmoCapacity { get; protected set; } = null!;

        public bool IsScarce { get; set; } = false;

        public bool CanDualwield { get; set; } = false;

        public ICollection<AmmoOption> AmmoOptions { get; protected set; }

        public void AddAmmoOption(AmmoAvailability availability, AmmoType ammoType, WeaponStatsOverride? statsOverride = null)
        {
            ArgumentNullException.ThrowIfNull(ammoType);

            if (AmmoOptions.Any(option => option.AmmoType.Id == ammoType.Id))
                throw new InvalidOperationException($"{Name} already has {ammoType.Name} as custom ammo.");

            AmmoOptions.Add(new AmmoOption(availability, this, ammoType, statsOverride));
        }
    }
}