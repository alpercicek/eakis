using EFlow.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Services
{
    public interface IDiagramService
    {
        Diagram GetDiagram(long id);
        Diagram[] GetAllDiagram();
        bool SaveOrUpdate(Diagram diagram);
        bool Delete(Diagram diagram);
    }
}
