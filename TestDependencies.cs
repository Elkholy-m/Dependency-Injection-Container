namespace IocContatainer;

public interface IWelcomer {
   string Welcome(string name);
}

public class Welcomer(IWriter writer) : IWelcomer {

    private readonly IWriter _writer = writer;

    public string Welcome(string name) {
        return _writer.Write( @$"=====================
Hello {name},
This is My Minmal Dependency Injection
=====================");
    }
}

public interface IWriter {
   string Write(string context);
}

public class Writer : IWriter {
    public string Write(string context) {
        return context;
    }
}

public  class GuidGeneratorService {
    public Guid RandGuid { get; set; } = Guid.NewGuid();
}
