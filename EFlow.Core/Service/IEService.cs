using EFlow.Core.Credential;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Core.Service
{
    public interface IEService
    {
        IAuthMember AuthMember { get; set; }
    }
}
