using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace POCSample.Logging
{
    public class CorrelationIdHandler : DelegatingHandler
    {
        private readonly string _correlationId;

        public CorrelationIdHandler(string correlationId)
        {
            _correlationId = correlationId;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.Add("X-Correlation-ID", _correlationId);
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
