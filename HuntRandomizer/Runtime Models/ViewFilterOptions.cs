using System.ComponentModel.DataAnnotations.Schema;

namespace HuntRandomizer.Runtime_Models
{
    [NotMapped]
    public class ViewFilterOptions
    {
        public ViewFilterOptions(int? weaponFamilyFilter = null) 
        {
            WeaponFamilyFilter = weaponFamilyFilter;
        }

        public int? WeaponFamilyFilter { get; set; }
    }
}
