using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EFlow.Domain.Entity;
using EFlow.Domain.Services;
using EFlow.UI.ActionFilters;
using Microsoft.AspNetCore.Mvc;

namespace EFlow.UI.Controllers
{
    [EFlowSession]
    public class MailGroupController : Controller
    {
        private readonly IMailGroupService mailGroupService;
        public MailGroupController(IMailGroupService _mailGroupService)
        {
            mailGroupService = _mailGroupService;
        }

        public IActionResult List()
        {
            return View(mailGroupService.GetAll());
        }
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(MailGroup mailGroup)
        {
            mailGroupService.SaveOrUpdate(mailGroup);
            //ViewBag.MailAddress = mailGroup.MailAddress?.Split(';')?.Where(x => !string.IsNullOrEmpty(x));
            ViewBag.AddMessage = "";
            return View("List", mailGroupService.GetAll());
        }

        public IActionResult Edit(long id)
        {
            var currentGroup = mailGroupService.Get(id);
            if (currentGroup == null)
                return View("List", mailGroupService.GetAll());

            ViewBag.MailAddress = currentGroup.MailAddress?.Split(';')?.Where(x=> !string.IsNullOrEmpty(x));
            return View(currentGroup);
        }

        [HttpPost]
        public IActionResult Edit(MailGroup mg)
        {
            var currentGroup = mailGroupService.Get(mg.RecId);
            if (currentGroup != null)
            {
                currentGroup.Code = mg.Code;
                currentGroup.Name = mg.Name;
                currentGroup.InUse = mg.InUse;
                currentGroup.MailAddress = mg.MailAddress;
                mailGroupService.SaveOrUpdate(currentGroup);
               
            }
            ViewBag.MailAddress = currentGroup.MailAddress?.Split(';')?.Where(x => !string.IsNullOrEmpty(x));
            return View(currentGroup);
        }

        public IActionResult Delete(long id)
        {
            var currentGroup = mailGroupService.Get(id);
            if (currentGroup != null)
                mailGroupService.Delete(currentGroup);
            return View("List", mailGroupService.GetAll());
        }
    }
}