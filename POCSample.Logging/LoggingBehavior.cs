using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.Logging
{
    public class LoggingBehavior : IOperationBehavior
    {
        private readonly ILogger _logger; private readonly double _threshold;
        public LoggingBehavior(ILogger logger, double threshold = 500) { _logger = logger; _threshold = threshold; }
        public void ApplyDispatchBehavior(OperationDescription od, DispatchOperation dop) =>
            dop.ParameterInspectors.Add(new LoggingParameterInspector(_logger, _threshold));
        public void AddBindingParameters(OperationDescription od, BindingParameterCollection bpc) { }
        public void ApplyClientBehavior(OperationDescription od, ClientOperation cop) { }
        public void Validate(OperationDescription od) { }
    }

}
