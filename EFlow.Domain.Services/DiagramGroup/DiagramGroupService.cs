using EFlow.Core.Repository;
using EFlow.Core.Service;
using EFlow.Domain.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace EFlow.Domain.Services
{
    public partial class DiagramGroupService : EServiceBase, IDiagramGroupService
    {
        private readonly IEFlowDBRepository<DiagramGroup> eFlowDB;
        public DiagramGroupService(IHttpContextAccessor accessor
                               , IEFlowDBRepository<DiagramGroup> _eFlowDB)
            : base(accessor)
        {
            eFlowDB = _eFlowDB;
        }

        public DiagramGroup SaveOrUpdateGroup(DiagramGroup package)
        {
            if (package.RecId == 0)
                package.UserId = AuthMember.RecId;
            else if (package.UserId != AuthMember.RecId) return null;

            eFlowDB.Save(package).Wait();
            return package;
        }

        public bool DeleteFlowGroup(DiagramGroup package)
        {
            if (package.UserId != AuthMember.RecId) return false;
            
            try
            {
                eFlowDB.Delete(package).Wait();
                return true;
            }
            catch (Exception ex)
            {
                
            }
            return false;
        }

        public DiagramGroup[] GetAllFlowGroup()
        {
            return eFlowDB.Query().Where(x => x.UserId == AuthMember.RecId).ToArray();
        }

        public DiagramGroup GetFlowGroup(long id)
        {
            return eFlowDB.Query().FirstOrDefault(x => x.UserId == AuthMember.RecId && x.RecId == id);
        }


    }
}
