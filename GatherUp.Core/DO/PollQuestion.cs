using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace GatherUp.Core.DO
{
    public class PollQuestion
    {
        public int Id { get; init; }
        public required string QuestionText { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public Dictionary<int, string> ParticipantResponses { get; set; } = new Dictionary<int, string>();
    }
}
