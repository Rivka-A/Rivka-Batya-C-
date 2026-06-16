using System.Diagnostics.CodeAnalysis;

namespace GatherUp.Core.DO
{
    public class Participant : Person
    {
        [SetsRequiredMembers]
        public Participant() { }

        public bool? IsAttending { get; set; } = null;
        public bool HasPaid { get; set; } = false;
        public decimal AmountContributed { get; set; } = 0.0m;
        public List<NotificationPreference> MailingPreferences { get; set; } = new List<NotificationPreference>();
    }
}
