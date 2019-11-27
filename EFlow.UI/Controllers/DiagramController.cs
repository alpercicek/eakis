using Microsoft.AspNetCore.Mvc;
using EFlow.Domain.Services;
using EFlow.UI.ActionFilters;
using EFlow.Domain.Entity;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace EFlow.UI
{
    [EFlowSession]
    public class DiagramController : Controller
    {
        private readonly IDiagramService diagramService;
        public DiagramController(IDiagramService _diagramService)
        {
            diagramService = _diagramService;
        }

        public IActionResult List()
        {
            return View(diagramService.GetAllDiagram());
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(Diagram diagram)
        {
            //mailGroupService.SaveOrUpdate(mailGroup);
            ////ViewBag.MailAddress = mailGroup.MailAddress?.Split(';')?.Where(x => !string.IsNullOrEmpty(x));
            //ViewBag.AddMessage = "";
            //return View("List", mailGroupService.GetAll());
            return View();
        }

        public IActionResult Edit(long id)
        {
            //var currentGroup = mailGroupService.Get(id);
            //if (currentGroup == null)
            //    return View("List", mailGroupService.GetAll());

            //ViewBag.MailAddress = currentGroup.MailAddress?.Split(';')?.Where(x => !string.IsNullOrEmpty(x));
            //return View(currentGroup);
            return View();
        }

        [HttpPost]
        public IActionResult Edit(Diagram diagram)
        {
            //var currentGroup = mailGroupService.Get(mg.RecId);
            //if (currentGroup != null)
            //{
            //    currentGroup.Code = mg.Code;
            //    currentGroup.Name = mg.Name;
            //    currentGroup.InUse = mg.InUse;
            //    currentGroup.MailAddress = mg.MailAddress;
            //    mailGroupService.SaveOrUpdate(currentGroup);

            //}
            //ViewBag.MailAddress = currentGroup.MailAddress?.Split(';')?.Where(x => !string.IsNullOrEmpty(x));
            //return View(currentGroup);
            return View();
        }

        public IActionResult Delete(long id)
        {
            var currentDiagram = diagramService.GetDiagram(id);
            if (currentDiagram != null) diagramService.Delete(currentDiagram);
            return View("List", diagramService.GetAllDiagram());
        }
    }
}
