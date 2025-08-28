using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.Infrastructure
{
    public class ContainerServiceBehavior : IServiceBehavior
    {
        private readonly SimpleContainer _container;
        public ContainerServiceBehavior(SimpleContainer container) => _container = container;

        public void ApplyDispatchBehavior(ServiceDescription sd, ServiceHostBase host)
        {
            foreach (var cd in host.ChannelDispatchers.OfType<ChannelDispatcher>())
            {
                foreach (var ep in cd.Endpoints)
                {
                    ep.DispatchRuntime.InstanceProvider = new ContainerInstanceProvider(sd.ServiceType, _container);
                }
            }
        }
        public void AddBindingParameters(ServiceDescription sd, ServiceHostBase shb, Collection<ServiceEndpoint> eps, BindingParameterCollection bpc) { }
        public void Validate(ServiceDescription sd, ServiceHostBase shb) { }
    }

    public class ContainerInstanceProvider : IInstanceProvider
    {
        private readonly Type _type;
        private readonly SimpleContainer _container;
        public ContainerInstanceProvider(Type type, SimpleContainer container) { _type = type; _container = container; }

        public object GetInstance(InstanceContext ic) => _container.Resolve(_type);
        public object GetInstance(InstanceContext ic, Message m) => GetInstance(ic);
        public void ReleaseInstance(InstanceContext ic, object instance) { }
    }

}
