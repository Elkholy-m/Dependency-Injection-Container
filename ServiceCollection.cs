namespace IocContatainer;

public class ServiceCollection {

    public readonly Dictionary<Type, ServiceDescription> types = [];

    public void RegisterService<TService>(LifeTime lifeTime) {
       RegisterValidation<TService>();
        types[typeof(TService)] = new ServiceDescription {
            ServiceType = typeof(TService),
            ServiceLifeTime = lifeTime
        };
    }

    public void RegisterService<TService>(TService service, LifeTime lifeTime) {
       RegisterValidation<TService>();
        types[typeof(TService)] = new ServiceDescription {
            ServiceType = typeof(TService),
            ServiceLifeTime = lifeTime,
            ServiceObject = service
        };
    }

    public void RegisterService<TInterface, TImplementation>(LifeTime lifeTime) {
       RegisterValidation<TImplementation>();
        types[typeof(TInterface)] = new ServiceDescription {
            ServiceType = typeof(TImplementation),
            ServiceLifeTime = lifeTime
        };
    }

    public void RegisterService<TInterface, TImplementation>(TImplementation service, LifeTime lifeTime) {
       RegisterValidation<TImplementation>();
        types[typeof(TInterface)] = new ServiceDescription {
            ServiceType = typeof(TImplementation),
            ServiceLifeTime = lifeTime,
            ServiceObject = service
        };
    }


    public DIContainer GetContainer() {
        return new DIContainer(types);
    }

    private static void RegisterValidation<TService>() {
        if (typeof(TService).IsAbstract)
            throw new Exception("Can't Register abstract class.");

        if (typeof(TService).IsInterface)
            throw new Exception("Can't Register interface class.");

        if (typeof(TService).IsAbstract && typeof(TService).IsSealed)
            throw new Exception("Can't Register static class.");
    }
}
