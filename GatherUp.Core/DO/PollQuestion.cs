using System.Xml.Serialization;

namespace GatherUp.Core.DO
{
    public class PollQuestion
    {
        [XmlAttribute]
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new List<string>();
        public List<ParticipantResponse> ParticipantResponses { get; set; } = new List<ParticipantResponse>();
    }

    public class ParticipantResponse
    {
        [XmlAttribute] public int ParticipantId { get; set; }
        [XmlAttribute] public string Answer { get; set; } = string.Empty;
    }
}
