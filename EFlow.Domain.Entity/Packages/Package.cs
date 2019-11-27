using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EFlow.Domain.Entity
{
    public partial class Package
    {
        public virtual long RecId { get; set; }
        public virtual short PackageType { get; set; }
        public virtual decimal Price { get; set; }
        public virtual decimal YearPrice { get; set; }
        public virtual string HeaderText { get; set; }
        public virtual string DetailText { get; set; }
        [DisplayName("Start Date")]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy-MM-ddThh:mm}")]
        public virtual DateTime? ValidityDate { get; set; }

        #region Not Maps! INFO: EFlow.Domain.Definations.PackagesType
        public virtual string PackageName { get; set; }
        public virtual string GroupName { get; set; } 
        #endregion
    }
}
