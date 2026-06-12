using System.Xml.Serialization;
using GatherUp.Core.interfaces;

namespace GatherUp.Core.DO
{
    public class VendorAllocation : IEntity
    {
        [XmlAttribute]
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal AmountOwed { get; set; }
        public bool HasReceipt { get; set; } = false;
        public List<ReceiptDetails> Receipts { get; set; } = new List<ReceiptDetails>();
    }
}
