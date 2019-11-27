using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Definations.ExternalAuthModels.LinkedIn.MailAddress
{

    public class LinkedInMailAddress
    {
        public Element[] elements { get; set; }
    }

    public class Element
    {
        public Handle handleMail { get; set; }
        public string handle { get; set; }
    }

    public class Handle
    {
        public string emailAddress { get; set; }
    }



}
