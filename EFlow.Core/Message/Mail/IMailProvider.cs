using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Core
{
    public interface IMailProvider
    {
        bool SendMessage(string subject, string message, string[] address);
    }
}
