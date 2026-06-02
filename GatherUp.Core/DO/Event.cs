using GatherUp.Core.Interfaces;

    namespace GatherUp.Core.DO;

    public class Event : IEntity
    {
        public int Id { get; set; }
        public required string Title { get; init; }
        public DateTime EventDate { get; set; }
        public string? Location { get; set; }

        public List<int> ParticipantIds { get; set; } = new();
        public int EventManagerId { get; set; }
        public int EventHostId { get; set; }
        public List<int> VendorIds { get; set; } = new();
        public List<int> PollIds { get; set; } = new();
    }