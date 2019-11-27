using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Entity.Users
{
    public class UsersMap : ClassMap<Users>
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
        }
    }
}
