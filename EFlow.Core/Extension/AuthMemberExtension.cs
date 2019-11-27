using EFlow.Core.Credential;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Core.Extension
{
    public static class AuthMemberExtension
    {
        public static AuthMember GetAuth(this ISession session)
        {
            var currentSession = session.GetString("cmMember");
            if (currentSession != null)
                return JsonConvert.DeserializeObject<AuthMember>(currentSession);
            return null;
        }

        public static void SetAuth(this ISession session, AuthMember authMember)
        {
            session.SetString("cmMember", JsonConvert.SerializeObject(authMember));
        }
    }
}
