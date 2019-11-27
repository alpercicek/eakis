using EFlow.Domain.Definations;
using EFlow.Domain.Utility.Attribute;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EFlow.Domain.Utility.Helper
{
    public class PackageTypeHelper
    {
        public static List<SelectListItem> GetSelectItems()
        {
            List<SelectListItem> listItems = new List<SelectListItem>();
            var packageTypes = Enum.GetValues(typeof(PackagesType));
            listItems.Add(new SelectListItem { Text = "Seçiniz..", Value = "-1", Selected=true });
            foreach (var item in packageTypes)
            {
                var readDisplay = ReadDisplayAttribute.Load(typeof(PackagesType), item);
                listItems.Add(new SelectListItem { Text = readDisplay.FirstOrDefault().Name, Value = ((long)item).ToString() });
            }
            return listItems;
        }

        public static List<SelectListItem> GetSelectItems(long selectedvalue)
        {
            List<SelectListItem> listItems = new List<SelectListItem>();
            var packageTypes = Enum.GetValues(typeof(PackagesType));
            listItems.Add(new SelectListItem { Text = "Seçiniz..", Value = "-1", Selected = true });
            foreach (var item in packageTypes)
            {
                var readDisplay = ReadDisplayAttribute.Load(typeof(PackagesType), item);
                if (selectedvalue == (long)item)
                    listItems.Add(new SelectListItem { Text = readDisplay.FirstOrDefault().Name, Value = ((long)item).ToString(), Selected =true });
                else
                    listItems.Add(new SelectListItem { Text = readDisplay.FirstOrDefault().Name, Value = ((long)item).ToString() });
            }
            return listItems;
        }
    }
}
