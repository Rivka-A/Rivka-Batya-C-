using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace GatherUp.Core.DO
{
    public class Participant : Person
    {
        public bool? IsAttending { get; set; } = null;
        public bool HasPaid { get; set; } = false;
        public decimal AmountContributed { get; set; } = 0.0m;
        public List<string> MailingPreferences { get; set; } = new List<string>();
    }
}
