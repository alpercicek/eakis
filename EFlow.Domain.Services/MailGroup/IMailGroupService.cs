using EFlow.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Services
{
    public interface IMailGroupService
    {
        MailGroup Get(long id);
        MailGroup[] GetAll();
        bool SaveOrUpdate(MailGroup mailGroup);
        bool Delete(MailGroup mailGroup);
    }
}
