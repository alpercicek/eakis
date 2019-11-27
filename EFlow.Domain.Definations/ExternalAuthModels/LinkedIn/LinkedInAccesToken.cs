using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Definations.ExternalAuthModels.LinkedIn
{
    public class LinkedInAccessToken
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
    }
}
