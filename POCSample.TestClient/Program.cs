using POCSample.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.TestClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 與 Server 端點一致的 binding & address
            var binding = new BasicHttpBinding();
            var endpoint = new EndpointAddress("http://localhost:8080/MyService");

            // 建立 ChannelFactory
            var factory = new ChannelFactory<IMyService>(binding, endpoint);

            // 建立通道
            IMyService channel = factory.CreateChannel();

            // 呼叫服務
            var result = channel.Hello("LIYING");
            Console.WriteLine("Service 回應: " + result);

            ((IClientChannel)channel).Close();
            factory.Close();
        }
    }
}
