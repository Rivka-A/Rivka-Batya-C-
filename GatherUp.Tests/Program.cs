using System;
using System.Collections.Generic;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using GatherUp.Infrastructure.Data;
using GatherUp.Infrastructure.Memory;
using GatherUp.Infrastructure.XML;

namespace GatherUp.Tests;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== תחילת בדיקת מערכת GatherUp ===");

        string xmlFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XML");
        string receiptsFolder = Path.Combine(xmlFolder, "Receipts");
        Directory.CreateDirectory(xmlFolder);
        Directory.CreateDirectory(receiptsFolder);

        foreach (var file in Directory.GetFiles(xmlFolder, "*.xml"))
            File.Delete(file);

        RunWithXml(xmlFolder, receiptsFolder);

        Console.WriteLine("\n=== הבדיקה הסתיימה בהצלחה! לחצי על מקש כלשהו ליציאה ===");
        Console.ReadKey();
    }

    static void RunWithMemory()
    {
        IRepository<Event> eventRepo = new MemoryRepository<Event>();
        IRepository<Poll> pollRepo = new MemoryRepository<Poll>();
        IRepository<Participant> participantRepo = new MemoryRepository<Participant>();
        IRepository<EventManager> managerRepo = new MemoryRepository<EventManager>();
        IRepository<EventHost> hostRepo = new MemoryRepository<EventHost>();
        IRepository<VendorAllocation> vendorRepo = new MemoryRepository<VendorAllocation>();

        InitializeData.Initialize(eventRepo, participantRepo, managerRepo, hostRepo, vendorRepo, pollRepo);

        AddAndPrintParticipants(participantRepo);
    }

    static void RunWithXml(string xmlFolder, string receiptsFolder)
    {
        IRepository<Event> eventRepo = new XmlRepository<Event>(xmlFolder);
        IRepository<Poll> pollRepo = new XmlRepository<Poll>(xmlFolder);
        IRepository<Participant> participantRepo = new XmlRepository<Participant>(xmlFolder);
        IRepository<EventManager> managerRepo = new XmlRepository<EventManager>(xmlFolder);
        IRepository<EventHost> hostRepo = new XmlRepository<EventHost>(xmlFolder);
        IRepository<VendorAllocation> vendorRepo = new XmlRepository<VendorAllocation>(xmlFolder);

        Console.WriteLine("\n[מבצעים איתחול נתונים מערכתי...]");
        InitializeData.Initialize(eventRepo, participantRepo, managerRepo, hostRepo, vendorRepo, pollRepo);

        AddAndPrintParticipants(participantRepo);
    }

    static void AddAndPrintParticipants(IRepository<Participant> participantRepo)
    {
        Console.WriteLine("\n--- משימה 1: הוספת 3 משתתפים חדשים ---");

        participantRepo.Add(new Participant { Id = 103, Name = "Yossi Levi", Email = "yossi.levi@example.com", IsAttending = true, HasPaid = true, AmountContributed = 150 });
        participantRepo.Add(new Participant { Id = 104, Name = "Meir Cohen", Email = "meir.cohen@example.com", IsAttending = false, HasPaid = false, AmountContributed = 0 });
        participantRepo.Add(new Participant { Id = 105, Name = "Shimon Peretz", Email = "shimon.p@example.com", IsAttending = true, HasPaid = false, AmountContributed = 0 });
        Console.WriteLine(" 3 המשתתפים החדשים התווספו בהצלחה למאגר.");

        Console.WriteLine("\n--- משימה 2: שליפת משתתף לפי מזהה ייחודי ---");
        int searchId = 103;
        var foundPerson = participantRepo.GetById(searchId);

        if (foundPerson != null)
        {
            Console.WriteLine($" נמצא משתתף בעל מזהה {searchId}:");
            Console.WriteLine($"   שם: {foundPerson.Name} | מייל: {foundPerson.Email} | שילם: {(foundPerson.HasPaid ? "כן" : "לא")}");
        }
        else
        {
            Console.WriteLine($" לא נמצא משתתף עם מזהה {searchId}");
        }

        Console.WriteLine("\n--- משימה 3: הדפסת רשימת כל המשתתפים במערכת ---");
        Console.WriteLine("--------------------------------------------------------------------------------");

        var allPeople = participantRepo.GetAll();
        int counter = 0;

        foreach (var participant in allPeople)
        {
            counter++;
            string attendanceStatus = participant.IsAttending == true ? "מאשר הגעה" :
                                      participant.IsAttending == false ? "לא מגיע" : "טרם השיב";
            Console.WriteLine($"{counter}. [ID: {participant.Id}] שם: {participant.Name} | מייל: {participant.Email} | סטטוס: {attendanceStatus} | שילם: {participant.AmountContributed} ש\"ח");
        }

        Console.WriteLine("--------------------------------------------------------------------------------");
        Console.WriteLine($"סך הכל נמצאו והודפסו {counter} משתתפים במערכת.");
    }
}
