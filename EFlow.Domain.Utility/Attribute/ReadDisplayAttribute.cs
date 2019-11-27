using EFlow.Domain.Definations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;

namespace EFlow.Domain.Utility.Attribute
{
    public class ReadDisplayAttribute
    {
        public static List<DisplayAttribute> Load(Type type, object whereField)
        {
            var packageStr = Enum.GetName(type, whereField);
            var memberInfos = type.GetMember(packageStr);
            var enumValueMemberInfo = memberInfos.FirstOrDefault(m => m.DeclaringType == type);
            var result = enumValueMemberInfo.GetCustomAttributes(typeof(DisplayAttribute), false);
            return result.ToList().Cast<DisplayAttribute>().ToList();
        }
    }
}


