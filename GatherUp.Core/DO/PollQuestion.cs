public class PollQuestion
    {
        public int Id { get; set; }
        public required string QuestionText { get; init; }
        public List<string> Options { get; set; } = new();
        
        public Dictionary<int, string> ParticipantSelections { get; set; } = new();
    }