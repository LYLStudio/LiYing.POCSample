using POCSample.Contract;
using POCSample.Infrastructure;
using POCSample.Logging;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.Services
{
    public class MyService : IMyService
    {
        private readonly ILogger _logger;
        public MyService(ILogger logger) { _logger = logger; }
        [Inject] public IDependency Dep { get; set; }

        public string Hello(string name)
        {
            _logger.Info($"Hello called with {name}");
            Dep?.DoSomething();
            return $"Hello, {name}";
        }
    }

}
