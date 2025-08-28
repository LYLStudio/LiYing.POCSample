using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.Infrastructure
{
    [AttributeUsage(AttributeTargets.Property)]
    public class InjectAttribute : Attribute { }

}
