using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.Logging
{
    public class RequestLogger : ILogger
    {
        public void Info(string message) => Console.WriteLine(message);
    }

}
