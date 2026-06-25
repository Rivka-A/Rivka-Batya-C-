using GatherUp.Core.DO;
using GatherUp.Core.interfaces;
using GatherUp.BL.Events;

namespace GatherUp.BL.Services;

/// <summary>
/// מחבר את ה-event handlers בין השירותים כך שבכל פעולה
/// יישלחו מיילים אוטומטיים לפי העדפות הנמענים.
/// נרשם כ-Scoped — פועל לאורך כל request.
/// </summary>
public class NotificationWiringService
{
    private readonly IRepository<EventManager> _managerRepo;
    private readonly IRepository<Participant> _participantRepo;
    private readonly IRepository<Event> _eventRepo;
    private readonly IEmailService _emailService;

    public NotificationWiringService(
        IRepository<EventManager> managerRepo,
        IRepository<Participant> participantRepo,
        IRepository<Event> eventRepo,
        IEmailService emailService)
    {
        _managerRepo = managerRepo;
        _participantRepo = participantRepo;
        _eventRepo = eventRepo;
        _emailService = emailService;
    }

    /// <summary>
    /// מחבר את כל ה-handlers הנדרשים לשירותים הנתונים.
    /// </summary>
    public void Wire(
        ParticipantService participantService,
        FinanceService financeService,
        PollService pollService,
        EventService eventService)
    {
        // ---- התראות למנהלים ----
        // אישור הגעה של משתתף → מייל לכל מנהל האירוע הרלוונטי
        participantService.ParticipantConfirmed += async (_, e) =>
        {
            var events = _eventRepo.GetAll()
                .Where(ev => ev.ParticipantIds.Contains(e.Participant.Id));
            foreach (var ev in events)
            {
                var manager = _managerRepo.GetById(ev.ManagerId);
                if (manager == null) continue;
                var status = e.IsAttending ? "אישר הגעה ✅" : "דחה הגעה ❌";
                await _emailService.SendAsync(
                    manager.Email,
                    "עדכון: אישור הגעה",
                    $"שלום {manager.Name},\n{e.Participant.Name} {status} לאירוע \"{ev.Title}\".");
            }
        };

        // תשלום שנרשם → מייל למנהל האירוע הרלוונטי
        financeService.PaymentReceived += async (_, e) =>
        {
            var events = _eventRepo.GetAll()
                .Where(ev => ev.ParticipantIds.Contains(e.Participant.Id));
            foreach (var ev in events)
            {
                var manager = _managerRepo.GetById(ev.ManagerId);
                if (manager == null) continue;
                await _emailService.SendAsync(
                    manager.Email,
                    "עדכון: תשלום התקבל 💰",
                    $"שלום {manager.Name},\n{e.Participant.Name} שילם {e.Amount:F2} ₪ עבור האירוע \"{ev.Title}\".");
            }
        };

        // תשובה לסקר → מייל למנהל
        pollService.PollAnswered += async (_, e) =>
        {
            var events = _eventRepo.GetAll()
                .Where(ev => ev.PollIds.Contains(e.PollId));
            foreach (var ev in events)
            {
                var manager = _managerRepo.GetById(ev.ManagerId);
                if (manager == null) continue;
                var participant = _participantRepo.GetById(e.ParticipantId);
                var participantName = participant?.Name ?? $"משתתף #{e.ParticipantId}";
                await _emailService.SendAsync(
                    manager.Email,
                    "עדכון: תשובה חדשה בסקר 📊",
                    $"שלום {manager.Name},\n{participantName} ענה על סקר #{e.PollId}: \"{e.Answer}\".");
            }
        };

        // ---- התראות למשתתפים ----
        // עדכון אירוע → מייל לכל משתתף שנרשם ל-EventUpdated
        eventService.EventUpdated += async (_, e) =>
        {
            var participants = _participantRepo.GetAll()
                .Where(p => e.UpdatedEvent.ParticipantIds.Contains(p.Id)
                         && p.MailingPreferences.Contains(NotificationPreference.EventUpdated));
            foreach (var p in participants)
            {
                await _emailService.SendAsync(
                    p.Email,
                    $"עדכון באירוע: {e.UpdatedEvent.Title} 📅",
                    $"שלום {p.Name},\nפרטי האירוע \"{e.UpdatedEvent.Title}\" עודכנו:\n{e.ChangeDescription}");
            }
        };

        // סקר חדש נוצר → מייל לכל משתתף שנרשם ל-PollCreated
        pollService.PollCreated += async (_, e) =>
        {
            // מצא את האירוע שמכיל את הסקר
            var events = _eventRepo.GetAll()
                .Where(ev => ev.PollIds.Contains(e.Poll.Id));
            foreach (var ev in events)
            {
                var participants = _participantRepo.GetAll()
                    .Where(p => ev.ParticipantIds.Contains(p.Id)
                             && p.MailingPreferences.Contains(NotificationPreference.PollCreated));
                foreach (var p in participants)
                {
                    await _emailService.SendAsync(
                        p.Email,
                        $"סקר חדש: {e.Poll.Title} 📋",
                        $"שלום {p.Name},\nנוצר סקר חדש באירוע \"{ev.Title}\": {e.Poll.Title}.\n{e.Poll.Description}\nאנא היכנס למערכת להצביע.");
                }
            }
        };
    }
}
