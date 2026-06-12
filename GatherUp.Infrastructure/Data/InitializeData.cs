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
            var manager = new EventManager { Id = 1, Name = "Yossi Cohen", Email = "yossi.cohen@gmail.com" };
            var host = new EventHost { Id = 2, Name = "Avi Levi", Email = "avi.levi@gmail.com" };
            managerRepo.Add(manager);
            hostRepo.Add(host);

            var participant1 = new Participant { Id = 101, Name = "Dan Israeli", Email = "dan.israeli@example.com", IsAttending = true, HasPaid = true, AmountContributed = 150 };
            var participant2 = new Participant { Id = 102, Name = "Ronit Shalom", Email = "ronit.shalom@example.com", IsAttending = null, HasPaid = false, AmountContributed = 0 };
            participantRepo.Add(participant1);
            participantRepo.Add(participant2);

            var vendor = new VendorAllocation { Id = 201, Name = "Best Catering", AmountOwed = 5000, HasReceipt = false };
            vendorRepo.Add(vendor);

            var question1 = new PollQuestion { Id = 1, QuestionText = "מתי נוח לכם לקיים את האירוע?", Options = new List<string> { "15/06/2026", "22/06/2026" } };
            var question2 = new PollQuestion { Id = 2, QuestionText = "איזה מיקום מתאים לכם?", Options = new List<string> { "אולם אירועים מרכזי", "גן אירועים" } };
            var poll1 = new Poll { Id = 301, Title = "סקר תאריך ומיקום", Description = "פרטים התחלתיים לקביעת האירוע", Questions = new List<PollQuestion> { question1, question2 } };
            pollRepo.Add(poll1);

            var question3 = new PollQuestion { Id = 3, QuestionText = "איזה סגנון אוכל מעדיפים?", Options = new List<string> { "בופה", "ישראלי", "אסיאתי" } };
            var poll2 = new Poll { Id = 302, Title = "סקר המשך", Description = "פרטים נוספים לאירוע", Questions = new List<PollQuestion> { question3 } };
            pollRepo.Add(poll2);

            var newEvent = new Event
            {
                Id = 501,
                Title = "מפגש פרויקט גמר GatherUp",
                Date = new System.DateTime(2026, 6, 22),
                Location = "אולם אירועים מרכזי",
                ManagerId = manager.Id,
                HostId = host.Id,
                ParticipantIds = new List<int> { participant1.Id, participant2.Id },
                VendorIds = new List<int> { vendor.Id },
                PollIds = new List<int> { poll1.Id, poll2.Id }
            };
            eventRepo.Add(newEvent);
        }
    }
}
