using GatherUp.Core.Interfaces;

namespace GatherUp.Core.DO;

public class Person : IEntity
{
    public int Id { get; set; }
    public required string Name { get; init; }
    public required string Email { get; init; }
}

