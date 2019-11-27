using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Entity
{
    public class Diagram
    {
        public virtual long RecId { get; set; }
        public virtual long UserId { get; set; }
        public virtual long DiagramGroupId { get; set; }
        public virtual short DiagramType { get; set; }
        public virtual string DiagramName { get; set; }
        public virtual string Operations { get; set; }
        public virtual string DiagramText { get; set; }
        public virtual bool IsPublish { get; set; }
        public virtual string PublishURL { get; set; }
        public virtual string Explanation { get; set; }
    }
}
