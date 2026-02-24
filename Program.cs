using IocContatainer;

ServiceCollection services = new();
services.RegisterService<GuidGeneratorService>(LifeTime.Singleton);
services.RegisterService<IWriter, Writer>(LifeTime.Transiant);
services.RegisterService<IWelcomer, Welcomer>(LifeTime.Transiant);

DIContainer container =services.GetContainer();

var welcomer = container.ResolveService<IWelcomer>();
Console.WriteLine(welcomer.Welcome("Mahmoud Elkholy"));

var guidService1 = container.ResolveService<GuidGeneratorService>();
var guidService2 = container.ResolveService<GuidGeneratorService>();

Console.WriteLine(guidService1.RandGuid);
Console.WriteLine(guidService2.RandGuid);
