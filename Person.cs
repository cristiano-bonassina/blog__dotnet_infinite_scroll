namespace blog__dotnet_infinite_scroll;

public class Person : IEntity
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public required string Name { get; set; }
    public int Age { get; set; }
}