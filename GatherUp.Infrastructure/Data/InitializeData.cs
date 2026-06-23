using System.Collections.Generic;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;

namespace GatherUp.Infrastructure.Data
{
    public static class InitializeData
    {
        public static void Initialize(
            IRepository<Event> eventRepo,
            IRepository<Participant> participantRepo,
            IRepository<EventManager> managerRepo,
            IRepository<EventHost> hostRepo,
            IRepository<VendorAllocation> vendorRepo,
            IRepository<Poll> pollRepo)
        {
            // --- משתמשים ---
            // Yossi: מנהל באירוע 501, משתתף באירוע 502
            // סיסמה = שם (לפי UserService.Login)
            var manager1 = new EventManager { Id = 1, Name = "Yossi Cohen", Email = "yossi@example.com" };
            var manager2 = new EventManager { Id = 2, Name = "Shira Katz", Email = "shira@example.com" };
            managerRepo.Add(manager1);
            managerRepo.Add(manager2);

            var host1 = new EventHost { Id = 10, Name = "Avi Levi", Email = "avi@example.com" };
            var host2 = new EventHost { Id = 11, Name = "Noa Bar", Email = "noa@example.com" };
            hostRepo.Add(host1);
            hostRepo.Add(host2);

            // Yossi גם משתתף באירוע 502
            var yossiAsParticipant = new Participant { Id = 100, Name = "Yossi Cohen", Email = "yossi@example.com", IsAttending = true, HasPaid = true, AmountContributed = 200,
                MailingPreferences = new List<NotificationPreference> { NotificationPreference.EventUpdated, NotificationPreference.PollCreated } };
            var participant1 = new Participant { Id = 101, Name = "Dana Israeli", Email = "dana@example.com", IsAttending = true, HasPaid = true, AmountContributed = 150,
                MailingPreferences = new List<NotificationPreference> { NotificationPreference.ParticipantConfirmed } };
            var participant2 = new Participant { Id = 102, Name = "Ronit Shalom", Email = "ronit@example.com", IsAttending = null, HasPaid = false, AmountContributed = 0,
                MailingPreferences = new List<NotificationPreference>() };
            participantRepo.Add(yossiAsParticipant);
            participantRepo.Add(participant1);
            participantRepo.Add(participant2);

            var vendor1 = new VendorAllocation { Id = 201, Name = "Best Catering", AmountOwed = 5000, HasReceipt = false };
            var vendor2 = new VendorAllocation { Id = 202, Name = "Sound & Light Pro", AmountOwed = 3000, HasReceipt = true };
            vendorRepo.Add(vendor1);
            vendorRepo.Add(vendor2);

            // --- סקרים לאירוע 501 ---
            var q1 = new PollQuestion { Id = 1, QuestionText = "מתי נוח לכם?", Options = new List<string> { "15/07/2026", "22/07/2026" } };
            var q2 = new PollQuestion { Id = 2, QuestionText = "איזה מיקום מועדף?", Options = new List<string> { "אולם אירועים", "גן אירועים" },
                ParticipantResponses = new List<ParticipantResponse> { new ParticipantResponse { ParticipantId = 101, Answer = "אולם אירועים" } } };
            var poll1 = new Poll { Id = 301, Title = "סקר תאריך ומיקום", Description = "קביעת פרטי האירוע הראשון", Questions = new List<PollQuestion> { q1, q2 } };
            pollRepo.Add(poll1);

            // --- סקרים לאירוע 502 ---
            var q3 = new PollQuestion { Id = 3, QuestionText = "סגנון אוכל מועדף?", Options = new List<string> { "בופה", "ישיבה מסודרת" } };
            var q4 = new PollQuestion { Id = 4, QuestionText = "האם תביאו ילדים?", Options = new List<string> { "כן", "לא" },
                ParticipantResponses = new List<ParticipantResponse> { new ParticipantResponse { ParticipantId = 100, Answer = "לא" } } };
            var poll2 = new Poll { Id = 302, Title = "סקר לוגיסטיקה", Description = "פרטים לוגיסטיים לאירוע השני", Questions = new List<PollQuestion> { q3, q4 } };
            pollRepo.Add(poll2);

            // --- אירוע 501: Yossi הוא המנהל ---
            var event1 = new Event
            {
                Id = 501,
                Title = "כנס טכנולוגיה 2026",
                Description = "כנס שנתי לאנשי טכנולוגיה",
                Date = new System.DateTime(2026, 7, 22),
                Location = "אולם אירועים מרכזי, תל אביב",
                ManagerId = manager1.Id,   // Yossi
                HostId = host1.Id,
                ParticipantIds = new List<int> { participant1.Id, participant2.Id },
                VendorIds = new List<int> { vendor1.Id },
                PollIds = new List<int> { poll1.Id }
            };
            eventRepo.Add(event1);

            // --- אירוע 502: Yossi הוא משתתף ---
            var event2 = new Event
            {
                Id = 502,
                Title = "מסיבת קיץ חברתית",
                Description = "ערב חברתי בלתי פורמלי",
                Date = new System.DateTime(2026, 8, 10),
                Location = "גן אירועים, הרצליה",
                ManagerId = manager2.Id,   // Shira
                HostId = host2.Id,
                ParticipantIds = new List<int> { yossiAsParticipant.Id, participant1.Id },
                VendorIds = new List<int> { vendor2.Id },
                PollIds = new List<int> { poll2.Id }
            };
            eventRepo.Add(event2);
        }
    }
}
