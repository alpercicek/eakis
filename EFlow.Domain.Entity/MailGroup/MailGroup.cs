using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Entity
{
    public partial class MailGroup
    {
        public virtual long RecId { get; set; }
        public virtual long UserId { get; set; }
        public virtual string Code { get; set; }
        public virtual string Name { get; set; }
        public virtual string MailAddress { get; set; }
        public virtual bool InUse { get; set; }
    }
}
