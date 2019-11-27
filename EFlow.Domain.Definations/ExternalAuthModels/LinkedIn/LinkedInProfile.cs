using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Definations.ExternalAuthModels.LinkedIn
{
    public class LinkedInProfile
    {
        public Firstname firstName { get; set; }
        public Lastname lastName { get; set; }
        public Profilepicture profilePicture { get; set; }
        public string id { get; set; }
    }

    public class Firstname
    {
        public Localized localized { get; set; }
        public Preferredlocale preferredLocale { get; set; }
    }

    public class Localized
    {
        public string en_US { get; set; }
        public string tr_TR { get; set; }
    }

    public class Preferredlocale
    {
        public string country { get; set; }
        public string language { get; set; }
    }

    public class Lastname
    {
        public Localized localized { get; set; }
        public Preferredlocale preferredLocale { get; set; }
    }


    public class Profilepicture
    {
        public string displayImage { get; set; }
        public Displayimage displayImage2 { get; set; }
    }

    public class Displayimage
    {
        public Paging paging { get; set; }
        public Element[] elements { get; set; }
    }

    public class Paging
    {
        public int count { get; set; }
        public int start { get; set; }
        public object[] links { get; set; }
    }

    public class Element
    {
        public string artifact { get; set; }
        public string authorizationMethod { get; set; }
        public Data data { get; set; }
        public Identifier[] identifiers { get; set; }
    }

    public class Data
    {
        public ComLinkedinDigitalmediaMediaartifactStillimage comlinkedindigitalmediamediaartifactStillImage { get; set; }
    }

    public class ComLinkedinDigitalmediaMediaartifactStillimage
    {
        public Storagesize storageSize { get; set; }
        public Storageaspectratio storageAspectRatio { get; set; }
        public string mediaType { get; set; }
        public Rawcodecspec rawCodecSpec { get; set; }
        public Displaysize displaySize { get; set; }
        public Displayaspectratio displayAspectRatio { get; set; }
    }

    public class Storagesize
    {
        public int width { get; set; }
        public int height { get; set; }
    }

    public class Storageaspectratio
    {
        public float widthAspect { get; set; }
        public float heightAspect { get; set; }
        public string formatted { get; set; }
    }

    public class Rawcodecspec
    {
        public string name { get; set; }
        public string type { get; set; }
    }

    public class Displaysize
    {
        public string uom { get; set; }
        public float width { get; set; }
        public float height { get; set; }
    }

    public class Displayaspectratio
    {
        public float widthAspect { get; set; }
        public float heightAspect { get; set; }
        public string formatted { get; set; }
    }

    public class Identifier
    {
        public string identifier { get; set; }
        public string file { get; set; }
        public int index { get; set; }
        public string mediaType { get; set; }
        public string identifierType { get; set; }
        public int identifierExpiresInSeconds { get; set; }
    }
}
