using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Core.Credential
{
    public class AuthMember : IAuthMember
    {
        public long RecId { get; set; }
        public string UserCode { get; set; }
        public short UserType { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public bool IsVerified { get; set; }

        public override string ToString()
        {
            return Name + " " + Surname;
        }
    }
}
