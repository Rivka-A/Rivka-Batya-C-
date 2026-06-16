using GatherUp.BL.Services;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using GatherUp.Infrastructure.Data;
using GatherUp.Infrastructure.Services;
using GatherUp.Infrastructure.XML;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== תחילת בדיקת מערכת GatherUp ===");

string xmlFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XML");
string receiptsFolder = Path.Combine(xmlFolder, "Receipts");
string emailLogPath = Path.Combine(xmlFolder, "emails.log");
Directory.CreateDirectory(xmlFolder);
Directory.CreateDirectory(receiptsFolder);

foreach (var file in Directory.GetFiles(xmlFolder, "*.xml"))
    File.Delete(file);

IRepository<Event> eventRepo = new XmlRepository<Event>(xmlFolder);
IRepository<Poll> pollRepo = new XmlRepository<Poll>(xmlFolder);
IRepository<Participant> participantRepo = new XmlRepository<Participant>(xmlFolder);
IRepository<EventManager> managerRepo = new XmlRepository<EventManager>(xmlFolder);
IRepository<EventHost> hostRepo = new XmlRepository<EventHost>(xmlFolder);
IRepository<VendorAllocation> vendorRepo = new XmlRepository<VendorAllocation>(xmlFolder);

IEmailService emailService = new FileEmailService(emailLogPath);

Console.WriteLine("\n[מבצעים איתחול נתונים מערכתי...]");
InitializeData.Initialize(eventRepo, participantRepo, managerRepo, hostRepo, vendorRepo, pollRepo);

var participantService = new ParticipantService(participantRepo, eventRepo, emailService);
var financeService = new FinanceService(participantRepo, vendorRepo, eventRepo, emailService);
var pollService = new PollService(pollRepo, eventRepo);
var eventService = new EventService(eventRepo, participantRepo, managerRepo, hostRepo, emailService);
var userService = new UserService(managerRepo, hostRepo, participantRepo);

Console.WriteLine("\n[מסך כניסה] מנהל מתחבר...");
var loggedInUser = userService.Login("yossi.cohen@gmail.com", "Yossi Cohen");
Console.WriteLine(loggedInUser != null
    ? $"התחברת בהצלחה! שלום {loggedInUser.Name}"
    : "שם משתמש או סיסמא שגויים.");

Console.WriteLine("\n[מסך הגדרות] מנהל בוחר התראות...");
var managerHandler = new ManagerNotificationHandler(
    managerId: 1,
    preferences: new List<NotificationPreference>
    {
        NotificationPreference.ParticipantConfirmed,
        NotificationPreference.PaymentReceived,
        NotificationPreference.PollAnswered
    },
    managerRepo: managerRepo,
    emailService: emailService);

managerHandler.Subscribe(participantService, financeService, pollService);
Console.WriteLine("המנהל נרשם לקבל התראות על: אישור הגעה, תשלום, תשובה לסקר.");

Console.WriteLine("\n[מסך אירועים] אירועים שהמנהל מנהל:");
var myEvents = eventService.GetEventsAsManager(1).ToList();
myEvents.ForEach(e => Console.WriteLine($"  - [{e.Id}] {e.Title} | {e.Date:dd/MM/yyyy} | {e.Location}"));

Console.WriteLine("\n[מסך משתתפים] הוספת 3 משתתפים חדשים לאירוע...");
int eventId = 501;

var newParticipants = new List<Participant>
{
    new() { Id = 103, Name = "Yossi Levi",   Email = "yossi.levi@example.com",  IsAttending = null, HasPaid = false,
            MailingPreferences = new() { NotificationPreference.PollCreated, NotificationPreference.EventUpdated } },
    new() { Id = 104, Name = "Meir Cohen",   Email = "meir.cohen@example.com",  IsAttending = null, HasPaid = false },
    new() { Id = 105, Name = "Shimon Peretz",Email = "shimon.p@example.com",    IsAttending = null, HasPaid = false,
            MailingPreferences = new() { NotificationPreference.PollCreated } }
};

newParticipants.ForEach(p =>
{
    participantService.AddParticipantToEvent(p, eventId);
    var handler = new ParticipantNotificationHandler(p, emailService);
    handler.Subscribe(pollService, eventService);
});

Console.WriteLine("3 משתתפים נוספו בהצלחה.");

Console.WriteLine("\n[מסך משתתף] Yossi Levi לוחץ 'אשר הגעה'...");
participantService.ConfirmAttendance(103, true);
Console.WriteLine("אישור הגעה נשמר. מנהל קיבל התראה.");

Console.WriteLine("\n[מסך תשלום] מנהל מסמן ש-Yossi Levi שילם...");
financeService.RegisterPayment(103, 150);
Console.WriteLine("תשלום נרשם. מנהל קיבל התראה.");

Console.WriteLine("\n[מסך סקרים] מנהל יוצר סקר חדש...");
pollService.CreatePoll(
    eventId,
    "סקר תפריט",
    "איזה אוכל להזמין?",
    new List<PollQuestion>
    {
        new() { Id = 10, QuestionText = "סגנון אוכל מועדף?", Options = new() { "בופה", "ישראלי", "אסיאתי" } }
    });
Console.WriteLine("סקר נוצר. משתתפים שנרשמו קיבלו התראה.");

Console.WriteLine("\n[מסך סקר] משתתפים מצביעים...");
int newPollId = pollRepo.GetAll().Max(p => p.Id);
pollService.SubmitVote(newPollId, questionId: 10, participantId: 101, answer: "בופה");
pollService.SubmitVote(newPollId, questionId: 10, participantId: 103, answer: "ישראלי");
pollService.SubmitVote(newPollId, questionId: 10, participantId: 101, answer: "אסיאתי");
Console.WriteLine("הצבעות נרשמו.");

Console.WriteLine("\n[מסך תוצאות סקר]");
var results = pollService.GetPollResults(newPollId);
foreach (var result in results)
{
    Console.WriteLine($"  שאלה: {result.QuestionText}");
    foreach (var opt in result.PercentageByOption)
        Console.WriteLine($"    {opt.Key}: {opt.Value}%");
}

Console.WriteLine("\n[מסך כספים] סיכום תקציב אירוע:");
var summary = financeService.GetFinanceSummary(eventId);
Console.WriteLine($"  סה\"כ הכנסות: {summary.TotalIncome} ש\"ח");
Console.WriteLine($"  סה\"כ הוצאות: {summary.TotalExpenses} ש\"ח");
Console.WriteLine($"  מאזן: {summary.Balance} ש\"ח");

Console.WriteLine("\n[מסך עדכון אירוע] מנהל משנה מיקום האירוע...");
var ev = eventRepo.GetById(eventId)!;
ev.Location = "גן אירועים חדש";
eventService.UpdateEvent(ev, "המיקום שונה לגן אירועים חדש");
Console.WriteLine("האירוע עודכן. משתתפים שנרשמו קיבלו התראה.");

Console.WriteLine("\n[מסך משתתפים] רשימת כל המשתתפים באירוע:");
Console.WriteLine("--------------------------------------------------------------------------------");
var allParticipants = participantService.GetEventParticipants(eventId).ToList();
for (int i = 0; i < allParticipants.Count; i++)
{
    var p = allParticipants[i];
    string status = p.IsAttending == true ? "מאשר הגעה" : p.IsAttending == false ? "לא מגיע" : "טרם השיב";
    Console.WriteLine($"{i + 1}. [ID:{p.Id}] {p.Name} | {p.Email} | {status} | שילם: {p.AmountContributed} ש\"ח");
}
Console.WriteLine("--------------------------------------------------------------------------------");
Console.WriteLine($"סה\"כ {allParticipants.Count} משתתפים.");

Console.WriteLine($"\nלוג מיילים נשמר ב: {emailLogPath}");
Console.WriteLine("\n=== הבדיקה הסתיימה בהצלחה! לחצי על מקש כלשהו ליציאה ===");
Console.ReadKey();
