using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Entity
{
    public partial class DiagramGroup
    {
        public virtual long RecId { get; set; }
        public virtual long UserId { get; set; }
        public virtual string GroupCode { get; set; }
        public virtual string GroupName { get; set; }
    }
}
