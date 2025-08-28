using POCSample.Contract;
using POCSample.Infrastructure;
using POCSample.Logging;
using POCSample.Services;

using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.TestHost
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var container = new SimpleContainer();
            container.Register<ILogger, RequestLogger>();
            container.Register<IDependency, DependencyImpl>();
            container.Register<IMyService, MyService>();

            var logger = container.Resolve<ILogger>();

            var baseAddress = new Uri("http://localhost:8080/MyService");
            var host = new ServiceHost(typeof(MyService), baseAddress);

            host.Description.Behaviors.Add(new ContainerServiceBehavior(container));

            host.AddServiceEndpoint(
                typeof(IMyService),
                new BasicHttpBinding(),
                ""
            );

            foreach (var ep in host.Description.Endpoints)
                foreach (var op in ep.Contract.Operations)
                    op.Behaviors.Add(new LoggingBehavior(logger, 500));

            // 🔹 開啟前輸出端點清單
            Console.WriteLine("=== Service Endpoints ===");
            foreach (var endpoint in host.Description.Endpoints)
            {
                Console.WriteLine($"Contract : {endpoint.Contract.ConfigurationName}");
                Console.WriteLine($"Binding  : {endpoint.Binding.Name}");
                Console.WriteLine($"Address  : {endpoint.Address.Uri}");
                Console.WriteLine(new string('-', 40));
            }
            Console.WriteLine("=========================");

            host.Open();
            Console.WriteLine("Service running at " + baseAddress);
            Console.ReadLine();
        }
    }
}
