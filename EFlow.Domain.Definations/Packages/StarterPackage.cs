using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace EFlow.Domain.Definations.Packages
{
    [Description("Başlangıç")]
    public enum StarterPackage
    {
        [Description("5 adet akış tanımı oluşturma")]
        FiveFlowCreater,
        [Description("1 adet akış paylaşımı.")]
        OnePublishFlow
    }
}
