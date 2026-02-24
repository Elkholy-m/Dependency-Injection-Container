using System.Reflection;

namespace IocContatainer;

public class DIContainer(Dictionary<Type, ServiceDescription> services)
{
    public TInterface ResolveService<TInterface>() {
        return (TInterface) Resolve(typeof(TInterface));
    }

    private object Resolve(Type InterfaceType) {

        if (!services.TryGetValue(InterfaceType, out var serviceDescription)){
            throw new Exception("Service is not registered yet ..!");
        }

        if (serviceDescription.ServiceLifeTime == LifeTime.Singleton
                && serviceDescription.ServiceObject != null)
        {
            return serviceDescription.ServiceObject;
        }

        var constructors = serviceDescription.ServiceType.GetConstructors();
        if (constructors.Length == 0)
            throw new Exception($"No public constructors for {serviceDescription.ServiceType.Name}");

        ConstructorInfo defaultConstructor = serviceDescription.ServiceType.GetConstructors()[0];

        // Recursion into the build of the constructor parameter
        object[] parameters =
            [.. defaultConstructor.GetParameters().Select(param => Resolve(param.ParameterType))];

        var instance = defaultConstructor.Invoke(parameters);


        if (serviceDescription.ServiceLifeTime == LifeTime.Singleton) {
            serviceDescription.ServiceObject = instance;
        }

        return instance;
    }
}
