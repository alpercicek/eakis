using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace EFlow.Domain.Definations
{
    public enum PremiumPackage
    {
        [Description("Oluşturulan anket yayınlanabilir.")]
        IsPublish,

        [Description("Sınırsız akış oluşturma.")]
        UnlimitedFlowCreate,

        [Description("5 adet akış")]    
        FiveFlowCreate
    }
}
