namespace IocContatainer;

public class ServiceDescription {
    public required Type ServiceType { get; init; }
    public LifeTime ServiceLifeTime { get; init; }
    public object? ServiceObject { get; set; } = null;
}
