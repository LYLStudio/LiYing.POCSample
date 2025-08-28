using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.Services
{
    public interface IDependency { void DoSomething(); }
    public class DependencyImpl : IDependency
    {
        public void DoSomething() => Console.WriteLine("Dependency executed.");
    }

}
