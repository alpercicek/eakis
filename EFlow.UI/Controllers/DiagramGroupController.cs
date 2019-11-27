using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EFlow.Core.Repository;
using EFlow.Domain.Entity;
using EFlow.Domain.Services;
using EFlow.UI.ActionFilters;
using Microsoft.AspNetCore.Mvc;

namespace EFlow.UI.Controllers
{
    [EFlowSession]
    public class DiagramGroupController : Controller
    {
        private readonly IDiagramGroupService diagramGroup;
        public DiagramGroupController(IDiagramGroupService _diagramGroup)
        {
            diagramGroup = _diagramGroup;
        }
        public IActionResult List()
        {
            return View(diagramGroup.GetAllFlowGroup());
        }

        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(DiagramGroup dg)
        {
            diagramGroup.SaveOrUpdateGroup(dg);
            return View(dg);
        }

        public IActionResult Edit(long id)
        {
            var currentGroup = diagramGroup.GetFlowGroup(id);
            return View(currentGroup);
        }

        [HttpPost]
        public IActionResult Edit(DiagramGroup dg)
        {
            var currentGroup = diagramGroup.GetFlowGroup(dg.RecId);
            if (currentGroup != null)
            {
                currentGroup.GroupCode = dg.GroupCode;
                currentGroup.GroupName = dg.GroupName;
                diagramGroup.SaveOrUpdateGroup(currentGroup);
            }
            return View(currentGroup);
        }

        public IActionResult Delete(long id)
        {
            var currentGroup = diagramGroup.GetFlowGroup(id);
            if (currentGroup != null)
                diagramGroup.DeleteFlowGroup(currentGroup);

            return View("List", diagramGroup.GetAllFlowGroup());
        }
    }
}