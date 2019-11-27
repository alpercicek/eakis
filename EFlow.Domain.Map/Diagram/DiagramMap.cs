using EFlow.Core.Data;
using EFlow.Domain.Entity;

namespace EFlow.Domain.Map
{
    public class DiagramMap : EntityMap<Diagram>
    {
        public DiagramMap()
        {
            Table("Diagram");
            Id(x => x.RecId);
            Map(x => x.UserId);
            Map(x => x.DiagramText);
            Map(x => x.DiagramName);
            Map(x => x.Operations);
            Map(x => x.DiagramGroupId);
            Map(x => x.DiagramType);
            Map(x => x.IsPublish);
            Map(x => x.PublishURL);
            Map(x => x.Explanation);
        }
    }
}
