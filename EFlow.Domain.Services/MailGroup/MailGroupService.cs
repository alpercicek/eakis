using EFlow.Core.Repository;
using EFlow.Core.Service;
using EFlow.Domain.Entity;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace EFlow.Domain.Services
{
    public class MailGroupService : EServiceBase, IMailGroupService
    {
        private readonly IEFlowDBRepository<MailGroup> repository;
        public MailGroupService(IHttpContextAccessor _accessor,
            IEFlowDBRepository<MailGroup> _repository) : base(_accessor)
        {
            repository = _repository;
        }

        public bool Delete(MailGroup mailGroup)
        {
            if (mailGroup.UserId != AuthMember.RecId) return false;
            repository.Delete(mailGroup).Wait();
            return true;
        }

        public MailGroup Get(long id)
        {
            return repository.Query().FirstOrDefault(x => x.RecId == id && x.UserId == AuthMember.RecId);
        }

        public MailGroup[] GetAll()
        {
            return repository.Query().Where(x=>x.UserId==AuthMember.RecId).ToArray();
        }

        public bool SaveOrUpdate(MailGroup mailGroup)
        {
            mailGroup.UserId = AuthMember.RecId;
            repository.Save(mailGroup).Wait();
            return true;
        }
    }
}
