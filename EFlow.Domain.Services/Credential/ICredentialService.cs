using EFlow.Core.Credential;
using EFlow.Core.Service;
using EFlow.Domain.Definations.Credential;
using EFlow.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Services
{
    public interface ICredentialService
    {
        IAuthMember Login(CredentialType credentialType, string userName, string password);
        IAuthMember ExternalProviderLogin(string id);
        IAuthMember CreateExternalCredential(Users user);
        IAuthMember CreateCredential(Users user);
    }
}
