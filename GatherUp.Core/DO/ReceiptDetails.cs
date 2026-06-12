using System.Xml.Serialization;
using GatherUp.Core.interfaces;

namespace GatherUp.Core.DO
{
    public record ReceiptDetails : IEntity
    {
        [XmlAttribute]
        public int Id { get; set; }
        public string ReceiptNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string FilePath { get; set; } = string.Empty;

        public ReceiptDetails() { }
    }
}
