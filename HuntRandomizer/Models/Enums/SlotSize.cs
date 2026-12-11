using System.ComponentModel.DataAnnotations;

namespace HuntRandomizer.Models.Enums
{
    public enum SlotSize : byte
    {
        [Display(Name = "Size 1")]
        Size1 = 1,

        [Display(Name = "Size 2")]
        Size2 = 2,

        [Display(Name = "Size 3")]
        Size3 = 3,

        [Display(Name = "Size 4")]
        Size4 = 4,

        [Display(Name = "Size 5")]
        Size5 = 5
    }
}