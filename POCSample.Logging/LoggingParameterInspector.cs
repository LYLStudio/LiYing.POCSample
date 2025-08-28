using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Dispatcher;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.Logging
{
    public class LoggingParameterInspector : IParameterInspector
    {
        private readonly ILogger _logger;
        private readonly double _warningThresholdMs;

        public LoggingParameterInspector(ILogger logger, double warningThresholdMs = 500)
        { _logger = logger; _warningThresholdMs = warningThresholdMs; }

        public object BeforeCall(string op, object[] inputs)
        {
            var cid = GetOrCreateCorrelationId();
            var ip = GetClientIp();
            var ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            _logger.Info($"[{ts}] [CID:{cid}] [IP:{ip}] → {op} args: {string.Join(", ", inputs ?? new object[0])}");
            return new Tuple<DateTime, string, string>(DateTime.Now, ip, cid);
        }

        public void AfterCall(string op, object[] outputs, object ret, object state)
        {
            var tuple = (Tuple<DateTime, string, string>)state;
            var start = tuple.Item1; var ip = tuple.Item2; var cid = tuple.Item3;
            var ms = (DateTime.Now - start).TotalMilliseconds;
            var ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var msg = $"[{ts}] [CID:{cid}] [IP:{ip}] ← {op} returned: {ret} (耗時 {ms:N0} ms)";
            if (ms > _warningThresholdMs) msg += " ⚠️ WARNING";
            _logger.Info(msg);
        }

        private string GetClientIp()
        {
            try
            {
                var props = OperationContext.Current?.IncomingMessageProperties;
                var ep = props?[RemoteEndpointMessageProperty.Name] as RemoteEndpointMessageProperty;
                return ep?.Address ?? "Unknown";
            }
            catch { return "Unknown"; }
        }

        private string GetOrCreateCorrelationId()
        {
            var headers = OperationContext.Current?.IncomingMessageHeaders;
            int idx = headers?.FindHeader("CorrelationId", "urn:trace") ?? -1;
            if (idx >= 0) return headers.GetHeader<string>(idx);
            var newId = Guid.NewGuid().ToString("N");
            headers?.Add(MessageHeader.CreateHeader("CorrelationId", "urn:trace", newId));
            return newId;
        }
    }

}
