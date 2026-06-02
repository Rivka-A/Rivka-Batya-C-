using System;
using GatherUp.Core.DO;
using GatherUp.Infrastructure.Data;
using GatherUp.Infrastructure.Data.Memory;

namespace GatherUp.Tests;

class Program
{
    static void Main(string[] args)
    {
        var eventRepo = new MemoryRepository<Event>();
        var participantRepo = new MemoryRepository<Participant>();
        var managerRepo = new MemoryRepository<EventManager>();
        var hostRepo = new MemoryRepository<EventHost>();
        var vendorRepo = new MemoryRepository<VendorAllocation>();
        var pollRepo = new MemoryRepository<Poll>();

        InitializeData.Initialize(eventRepo, participantRepo, managerRepo, hostRepo, vendorRepo, pollRepo);
        
        var newParticipant1 = new Participant 
        { 
            Id = 103, 
            Name = "Yossi Levi", 
            Email = "yossi.levi@example.com", 
            IsAttending = true, 
            HasPaid = true, 
            AmountContributed = 150 
        };
        var newParticipant2 = new Participant 
        { 
            Id = 104, 
            Name = "Meir Cohen", 
            Email = "meir.cohen@example.com", 
            IsAttending = false, 
            HasPaid = false, 
            AmountContributed = 0 
        };
        var newParticipant3 = new Participant 
        { 
            Id = 105, 
            Name = "Shimon Peretz", 
            Email = "shimon.p@example.com", 
            IsAttending = true, 
            HasPaid = false, 
            AmountContributed = 0 
        };

        participantRepo.Add(newParticipant1);
        participantRepo.Add(newParticipant2);
        participantRepo.Add(newParticipant3);
        Console.WriteLine("3 המשתתפים החדשים התווספו בהצלחה.");

        int searchId = 103;
        var foundParticipant = participantRepo.GetById(searchId);
        
        if (foundParticipant != null)
        {
            Console.WriteLine($"נמצא משתתף בעל מזהה {searchId}:");
            Console.WriteLine($"שם: {foundParticipant.Name}, מייל: {foundParticipant.Email}, שילם: {foundParticipant.HasPaid}");
        }
        else
        {
            Console.WriteLine($"לא נמצא משתתף עם מזהה {searchId}");
        }

        Console.WriteLine("\n--- משימה 3: הדפסת רשימת כל המשתתפים במערכת ---");
        var allParticipants = participantRepo.GetAll();
        
        foreach (var participant in allParticipants)
        {
            string attendanceStatus = participant.IsAttending == true ? "מאשר הגעה" : 
                                      participant.IsAttending == false ? "לא מגיע" : "טרם השיב";
                                      
            Console.WriteLine($"[ID: {participant.Id}] שם: {participant.Name} | מייל: {participant.Email} | סטטוס: {attendanceStatus} | שילם: {participant.AmountContributed} ש\"ח");
        }

        Console.WriteLine("\n--- הבדיקה הסתיימה בהצלחה! ---");
    }
}