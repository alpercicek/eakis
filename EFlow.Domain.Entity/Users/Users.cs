using System;

namespace EFlow.Domain.Entity
{
    public partial class Users
    {
        public virtual long RecId { get; set; }
        public virtual string UserCode { get; set; }
        public virtual string Password { get; set; }
        public virtual Int16 UserType { get; set; }
        public virtual string Name { get; set; }
        public virtual string Surname { get; set; }

        public virtual bool IsVerified { get; set; }
        public virtual string VerifiedCode { get; set; }
        public virtual string ExternalAuthId { get; set; }
    }
}
