using EFlow.Core.Data;
using EFlow.Domain.Entity;

namespace EFlow.Domain.Map
{
    public class PackageMap : EntityMap<Package>
    {
        public PackageMap()
        {
            Table("Packages");
            Id(x => x.RecId);
            Map(x => x.DetailText);
            Map(x => x.PackageType);
            Map(x => x.Price);
            Map(x => x.YearPrice);
            Map(x => x.HeaderText);
            Map(x => x.ValidityDate).Nullable();
        }
    }
}
