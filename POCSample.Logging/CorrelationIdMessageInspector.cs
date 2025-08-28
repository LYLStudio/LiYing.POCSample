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
    public class CorrelationIdMessageInspector : IClientMessageInspector
    {
        private readonly string _correlationId;

        public CorrelationIdMessageInspector(string correlationId)
        {
            _correlationId = correlationId;
        }

        public object BeforeSendRequest(ref Message request, IClientChannel channel)
        {
            request.Headers.Add(MessageHeader.CreateHeader("CorrelationId", "urn:trace", _correlationId));
            return null;
        }

        public void AfterReceiveReply(ref Message reply, object correlationState) { }
    }
}
