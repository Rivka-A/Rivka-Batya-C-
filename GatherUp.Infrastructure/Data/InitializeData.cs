using GatherUp.Core.DO;
using GatherUp.Core.Interfaces;

namespace GatherUp.Infrastructure.Data;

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
        var manager = new EventManager { Id = 1, Name = "Yossi Cohen", Email = "yossi.cohen@example.com" };
        var host = new EventHost { Id = 2, Name = "Avi Levi", Email = "avi.levi@example.com" };
        
        managerRepo.Add(manager);
        hostRepo.Add(host);

        var participant1 = new Participant 
        { 
            Id = 101, 
            Name = "Dan Israeli", 
            Email = "dan.israeli@example.com", 
            IsAttending = true, 
            HasPaid = true, 
            AmountContributed = 150 
        };
        
        var participant2 = new Participant 
        { 
            Id = 102, 
            Name = "Ronit Shalom", 
            Email = "ronit.shalom@example.com", 
            IsAttending = null, // טרם השיב
            HasPaid = false, 
            AmountContributed = 0 
        };

        participantRepo.Add(participant1);
        participantRepo.Add(participant2);

        var vendor = new VendorAllocation 
        { 
            Id = 201, 
            Name = "Best Catering", 
            AmountOwed = 5000, 
            HasReceipt = false 
        };
        vendorRepo.Add(vendor);

        var question1 = new PollQuestion 
        { 
            Id = 1, 
            QuestionText = "מתי נוח לכם לקיים את האירוע?", 
            Options = new List<string> { "15/06/2026", "22/06/2026" } 
        };
        
        var poll1 = new Poll 
        { 
            Id = 301, 
            Title = "סקר תאריך ומיקום", 
            Description = "פרטים התחלתיים לקביעת האירוע",
            Questions = new List<PollQuestion> { question1 }
        };
        pollRepo.Add(poll1);

        var newEvent = new Event
        {
            Id = 501,
            Title = "מפגש פרויקט גמר GatherUp",
            EventDate = new DateTime(2026, 6, 22),
            Location = "אולם אירועים מרכזי",
            EventManagerId = manager.Id,
            EventHostId = host.Id,
            ParticipantIds = new List<int> { participant1.Id, participant2.Id },
            VendorIds = new List<int> { vendor.Id },
            PollIds = new List<int> { poll1.Id }
        };
        eventRepo.Add(newEvent);
    }
}