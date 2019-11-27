using EFlow.Core.Data;
using EFlow.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Map
{
    public class MailGroupMap : EntityMap<MailGroup>
    {
        public MailGroupMap()
        {
            Table("MailGroup");
            Id(x => x.RecId);
            Map(x => x.UserId);
            Map(x => x.Code);
            Map(x => x.Name);
            Map(x => x.MailAddress);
            Map(x => x.InUse);
        }
    }
}
