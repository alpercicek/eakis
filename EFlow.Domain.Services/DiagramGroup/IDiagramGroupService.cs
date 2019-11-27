using EFlow.Domain.Entity;

namespace EFlow.Domain.Services
{
    public interface IDiagramGroupService
    {
        DiagramGroup GetFlowGroup(long id);
        DiagramGroup[] GetAllFlowGroup();
        DiagramGroup SaveOrUpdateGroup(DiagramGroup package);
        bool DeleteFlowGroup(DiagramGroup package);
    }
}
