using EFlow.Core.Data;
using EFlow.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Map
{
    public class DiagramGroupMap : EntityMap<DiagramGroup>
    {
        public DiagramGroupMap()
        {
            Table("DiagramGroup");
            Id(x => x.RecId);
            Map(x => x.UserId);
            Map(x => x.GroupCode);
            Map(x => x.GroupName);
        }
    }
}

