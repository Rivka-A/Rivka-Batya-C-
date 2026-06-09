using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GatherUp.Core.interfaces;

namespace GatherUp.Core.DO
{
    public class Poll: IEntity
    {
        public int Id { get;set; }
        public required string Title { get; set; }
        public string? Description { get; set; }
        public List<PollQuestion> Questions { get; set; } = new List<PollQuestion>();
    }
}