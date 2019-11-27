using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EFlow.Core.Repository;
using EFlow.Core.Service;
using EFlow.Domain.Entity;
using Microsoft.AspNetCore.Http;

namespace EFlow.Domain.Services
{
    public class DiagramService : EServiceBase, IDiagramService
    {
        private readonly IEFlowDBRepository<Diagram> repository;
        public DiagramService(IHttpContextAccessor accessor, IEFlowDBRepository<Diagram> _repository)
            :base(accessor)
        {
            repository = _repository;
        }
        public bool Delete(Diagram diagram)
        {
            repository.Delete(diagram);
            return true;
        }

        public Diagram[] GetAllDiagram()
        {
            return repository.Query().Where(x => x.UserId == AuthMember.RecId).ToArray();
        }

        public Diagram GetDiagram(long id)
        {
            return repository.Query().FirstOrDefault(x => x.RecId == id && x.UserId == AuthMember.RecId);
        }

        public bool SaveOrUpdate(Diagram diagram)
        {
            repository.Save(diagram);
            return true;
        }
    }
}
