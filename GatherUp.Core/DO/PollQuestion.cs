using System.Xml.Serialization;

namespace GatherUp.Core.DO
{
    public class PollQuestion
    {
        [XmlAttribute]
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new List<string>();
        [XmlIgnore]
        public Dictionary<int, string> ParticipantResponses { get; set; } = new Dictionary<int, string>();
    }
}
