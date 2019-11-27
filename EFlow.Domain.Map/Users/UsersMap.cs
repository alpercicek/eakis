using EFlow.Core.Data;
using EFlow.Domain.Entity;
using FluentNHibernate.Mapping;

namespace EFlow.Domain.Map
{
    public class UsersMap : EntityMap<Users>
    {
        public UsersMap()
        {
            Table("Users");
            Id(x => x.RecId);
            Map(x => x.Name);
            Map(x => x.Surname);
            Map(x => x.UserCode);
            Map(x => x.UserType);
            Map(x => x.Password);

            Map(x => x.IsVerified);
            Map(x => x.VerifiedCode);
            Map(x => x.ExternalAuthId);

        }
    }
}
