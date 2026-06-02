using GatherUp.Core.Interfaces;

namespace GatherUp.Core.DO;

public class Poll : IEntity
{
    public int Id { get; set; }
    public required string Title { get; init; }
    public string? Description { get; set; }
    public List<PollQuestion> Questions { get; set; } = new();
}