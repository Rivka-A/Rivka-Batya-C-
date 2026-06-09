using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

using GatherUp.Core.interfaces;

namespace GatherUp.Core.DO
{
    public class VendorAllocation : IEntity
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public decimal AmountOwed { get; set; }
        public bool HasReceipt { get; set; } = false;
        public List<ReceiptDetails> Receipts { get; set; } = new List<ReceiptDetails>();
    }
}
