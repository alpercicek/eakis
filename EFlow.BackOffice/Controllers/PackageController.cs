using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using EFlow.Domain.Definations;
using EFlow.Domain.Entity;
using EFlow.Domain.Services;
using EFlow.Domain.Utility.Attribute;
using EFlow.Domain.Utility.Helper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace EFlow.BackOffice.Controllers
{
    public class PackageController : Controller
    {
        readonly IPackageService packageService;
        public PackageController(IPackageService packageService)
        {
            this.packageService = packageService;
        }

        public IActionResult Index()
        {
            return View(packageService.GetAllPackage());
        }

        public IActionResult AddPackage()
        {
            ViewBag.PackageType = PackageTypeHelper.GetSelectItems();
            return View(new Package());
        }

        [HttpPost]
        public IActionResult AddPackage(Package package)
        {
            packageService.AddPackage(package);
            ViewBag.PackageType = PackageTypeHelper.GetSelectItems();
            return View(package);
        }

        public IActionResult EditPackage(long id)
        {
            var package = packageService.GetPackage(id);
            ViewBag.PackageType = PackageTypeHelper.GetSelectItems(package.PackageType);
            return View(package);
        }


        [HttpPost]
        public IActionResult EditPackage(Package package)
        {
            var currentPackage = packageService.GetPackage(package.RecId);
            currentPackage.DetailText = package.DetailText;
            currentPackage.HeaderText = package.HeaderText;
            currentPackage.PackageType = package.PackageType;
            currentPackage.Price = package.Price;
            currentPackage.ValidityDate = package.ValidityDate;
            currentPackage.YearPrice = package.YearPrice;
            packageService.UpdatePackage(currentPackage);
            return RedirectToAction("Index");
        }

        public IActionResult DeletePackage(long id)
        {
            var package = packageService.GetPackage(id);
            packageService.DeletePackage(package);
            return RedirectToAction("Index");
        }
    }
}