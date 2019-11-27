using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EFlow.Domain.Definations
{
    [Description("Paket Tipleri")]
    public enum PackagesType : long
    {
        [Display(Name = "Başlangıç", GroupName = "StarterPackage")]
        Starter = 1,
        [Display(Name = "Orta", GroupName = "MediumPackage")]
        Medium = 2,
        [Display(Name = "Sınırsız", GroupName = "PremiumPackage")]
        Premium = 3
    }
}
