using EFlow.Core.Credential;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using EFlow.Core.Extension;
using Microsoft.Extensions.DependencyInjection;

namespace EFlow.Core.Service
{
    public abstract class EServiceBase : IEService
    {
        public IAuthMember AuthMember { get; set; }
        public EServiceBase(IHttpContextAccessor accessor)
        {
            AuthMember = accessor?.HttpContext?.Session?.GetAuth();
        }
    }
}
