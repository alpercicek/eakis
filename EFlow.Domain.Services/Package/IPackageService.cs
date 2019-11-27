using EFlow.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Domain.Services
{
    public interface IPackageService
    {
        Package GetPackage(long id);
        Package[] GetAllPackage();
        Package UpdatePackage(Package package);
        Package AddPackage(Package package);
        bool DeletePackage(Package package);
    }
}
