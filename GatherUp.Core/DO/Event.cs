using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GatherUp.Core.interfaces;

namespace GatherUp.Core.DO
{
    public class Event: IEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;
        public int ManagerId { get; set; }
        public int HostId { get; set; }
        public List<int> ParticipantIds { get; set; } = new List<int>();
        public List<int> VendorIds { get; set; } = new List<int>();
        public List<int> PollIds { get; set; } = new List<int>();
    }
}
