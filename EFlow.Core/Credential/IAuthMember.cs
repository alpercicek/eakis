using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Core.Credential
{
    public interface IAuthMember
    {
        long RecId { get; set; }
        string UserCode { get; set; }
        short UserType { get; set; }
        string Name { get; set; }
        string Surname { get; set; }
        bool IsVerified { get; set; }
    }
}
