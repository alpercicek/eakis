using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Entity.Users
{
    public partial class Users
    {
        public virtual long RecId { get; set; }
        public virtual string UserCode { get; set; }
        public virtual string Password { get; set; }
        public virtual Int16 UserType { get; set; }
        public virtual string Name { get; set; }
        public virtual string Surname { get; set; }
    }
}
