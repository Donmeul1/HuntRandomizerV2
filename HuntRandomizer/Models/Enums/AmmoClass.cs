using System.ComponentModel.DataAnnotations;

namespace HuntRandomizer.Models.Enums
{
    public enum AmmoClass : byte
    {
        Compact = 1,

        Medium = 2,

        Long = 3,

        [Display(Name = "Special long")]
        SpecialLong = 4,

        Arrow = 5,

        Bolt = 6,

        Harpoon = 7
    }
}