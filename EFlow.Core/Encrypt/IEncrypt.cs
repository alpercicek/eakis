using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Core
{
    public interface IEncrypt
    {
        string EncryptData(string value);
        string DecryptData(string value);
    }
}
