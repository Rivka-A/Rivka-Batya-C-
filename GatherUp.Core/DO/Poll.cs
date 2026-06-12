using System.Xml.Serialization;
using GatherUp.Core.interfaces;

namespace GatherUp.Core.DO
{
    public class Poll : IEntity
    {
        [XmlAttribute]
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<PollQuestion> Questions { get; set; } = new List<PollQuestion>();
    }
}
