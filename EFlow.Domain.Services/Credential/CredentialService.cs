using EFlow.Core;
using EFlow.Core.Credential;
using EFlow.Core.Repository;
using EFlow.Core.Service;
using EFlow.Domain.Definations.Credential;
using EFlow.Domain.Entity;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace EFlow.Domain.Services
{
    public class CredentialService : EServiceBase, ICredentialService
    {
        private readonly IEFlowDBRepository<Users> userContext;
        private readonly IEncrypt encrypt;
        public CredentialService(IEFlowDBRepository<Users> _userContext, IEncrypt _encrypt)
            : base(null)
        {
            userContext = _userContext;
            encrypt = _encrypt;
        }

        public IAuthMember Login(CredentialType credentialType, string userName, string password)
        {
            AuthMember credentialMember = null;

            Users currentUser = userContext.Query().FirstOrDefault(x => x.UserType == (short)credentialType
           && x.UserCode == userName && x.Password == encrypt.EncryptData(password));
            if (currentUser != null)
            {
                credentialMember = new AuthMember
                {
                    Name = currentUser.Name,
                    Surname = currentUser.Surname,
                    RecId = currentUser.RecId,
                    UserCode = currentUser.UserCode,
                    UserType = currentUser.UserType,
                    IsVerified = currentUser.IsVerified
                };
            }
            return credentialMember;
        }

        public IAuthMember ExternalProviderLogin(string id)
        {
            AuthMember credentialMember = null;

            if (string.IsNullOrEmpty(id)) return credentialMember;

            Users currentUser = userContext.Query().FirstOrDefault(x => x.UserType == (short)CredentialType.User
           && x.ExternalAuthId!=null && x.ExternalAuthId == id);
            if (currentUser != null)
            {
                credentialMember = new AuthMember
                {
                    Name = currentUser.Name,
                    Surname = currentUser.Surname,
                    RecId = currentUser.RecId,
                    UserCode = currentUser.UserCode,
                    UserType = currentUser.UserType,
                    IsVerified = currentUser.IsVerified
                };
            }

            return credentialMember;
        }

        public IAuthMember CreateExternalCredential(Users user)
        {
            AuthMember credentialMember = null;

            userContext.Save(user).Wait();

            if (user.RecId > 0)
            {
                credentialMember = new AuthMember
                {
                    Name = user.Name,
                    Surname = user.Surname,
                    RecId = user.RecId,
                    UserCode = user.UserCode,
                    UserType = user.UserType,
                    IsVerified = user.IsVerified
                };
            }
            return credentialMember;
        }

        public IAuthMember CreateCredential(Users user)
        {
            AuthMember credentialMember = null;

            user.Password = encrypt.EncryptData(user.Password);
            user.IsVerified = false;
            user.VerifiedCode = encrypt.EncryptData(user.Password).Substring(0, 5);
            user.UserType = (short)CredentialType.User;

            userContext.Save(user).Wait();

            if (user.RecId > 0)
            {
                credentialMember = new AuthMember
                {
                    Name = user.Name,
                    Surname = user.Surname,
                    RecId = user.RecId,
                    UserCode = user.UserCode,
                    UserType = user.UserType,
                    IsVerified = user.IsVerified
                };
            }
            return credentialMember;

        }
    }
}
