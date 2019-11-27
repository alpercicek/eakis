using System;
using System.Collections.Generic;
using System.Text;
using EFlow.Core.Repository;
using EFlow.Domain.Entity;
using System.Linq;
using EFlow.Core.Service;
using EFlow.Domain.Definations;
using System.ComponentModel.DataAnnotations;
using EFlow.Domain.Utility.Attribute;
using Microsoft.AspNetCore.Http;

namespace EFlow.Domain.Services
{
    public class PackageService : EServiceBase, IPackageService
    {
        readonly IEFlowDBRepository<Package> packageRepository;
        public PackageService(IHttpContextAccessor accessor
            , IEFlowDBRepository<Package> packageRepository)
            : base(accessor)
        {
            this.packageRepository = packageRepository;
        }
        public Package AddPackage(Package package)
        {
            packageRepository.Save(package).Wait();

            return package;
        }

        public bool DeletePackage(Package package)
        {
            packageRepository.Delete(package).Wait();
            return true;
        }

        public Package[] GetAllPackage()
        {
            var packages = packageRepository.Query().ToArray();
            foreach (var package in packages)
            {
                if (package.PackageType == 0) continue;
                var readDisplay = ReadDisplayAttribute.Load(typeof(PackagesType), package.PackageType);
                if (readDisplay?.Count > 0)
                {
                    package.PackageName = readDisplay.FirstOrDefault().Name;
                    package.GroupName = readDisplay.FirstOrDefault().GroupName;
                }
            }
            return packages;
        }

        public Package GetPackage(long id)
        {
            return packageRepository.Query().FirstOrDefault(x => x.RecId == id);
        }

        public Package UpdatePackage(Package package)
        {
            packageRepository.Save(package).Wait();
            return package;
        }
    }
}
