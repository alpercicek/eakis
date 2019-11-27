using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFlow.Core.Data
{
    public class EntityMap<T> : ClassMap<T> where T : class
    {
    }
}
