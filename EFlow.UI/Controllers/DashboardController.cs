using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using EFlow.UI.ActionFilters;
using Microsoft.AspNetCore.Mvc;

namespace EFlow.UI.Controllers
{
    [EFlowSession]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}