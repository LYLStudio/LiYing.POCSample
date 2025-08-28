using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace POCSample.Infrastructure
{
    public class SimpleContainer
    {
        private readonly Dictionary<Type, Func<object>> _registrations = new Dictionary<Type, Func<object>>();

        public void Register<TService, TImpl>() where TImpl : TService
            => _registrations[typeof(TService)] = () => CreateInstance(typeof(TImpl));

        public void RegisterSingleton<TService>(TService instance)
            => _registrations[typeof(TService)] = () => instance;

        public TService Resolve<TService>() => (TService)Resolve(typeof(TService));

        public object Resolve(Type serviceType)
        {
            if (_registrations.TryGetValue(serviceType, out var creator))
                return creator();
            if (!serviceType.IsAbstract)
                return CreateInstance(serviceType);
            throw new InvalidOperationException("No registration for " + serviceType);
        }

        private object CreateInstance(Type implType)
        {
            var ctor = implType.GetConstructors()
                .OrderByDescending(c => c.GetParameters().Length)
                .FirstOrDefault();
            var args = ctor?.GetParameters().Select(p => Resolve(p.ParameterType)).ToArray() ?? new object[0];
            var instance = Activator.CreateInstance(implType, args);

            foreach (var prop in implType.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (prop.CanWrite && Attribute.IsDefined(prop, typeof(InjectAttribute)))
                {
                    var dep = Resolve(prop.PropertyType);
                    prop.SetValue(instance, dep);
                }
            }
            return instance;
        }
    }

}
