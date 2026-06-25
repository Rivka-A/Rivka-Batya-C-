using GatherUp.BL.Events;
using GatherUp.Core.DO;
using GatherUp.Core.Exceptions;
using GatherUp.Core.interfaces;

namespace GatherUp.BL.Services;

public class ParticipantService
{
    private readonly IRepository<Participant> _participantRepo;
    private readonly IRepository<Event> _eventRepo;
    private readonly IEmailService _emailService;

    public event EventHandler<ParticipantConfirmedEventArgs>? ParticipantConfirmed;

    public ParticipantService(
        IRepository<Participant> participantRepo,
        IRepository<Event> eventRepo,
        IEmailService emailService)
    {
        _participantRepo = participantRepo;
        _eventRepo = eventRepo;
        _emailService = emailService;
    }

    public void RegisterParticipant(Participant participant)
    {
        if (string.IsNullOrWhiteSpace(participant.Name))
            throw new InvalidInputException("שם המשתתף הוא שדה חובה.");
        if (string.IsNullOrWhiteSpace(participant.Email))
            throw new InvalidInputException("כתובת המייל היא שדה חובה.");
        if (!IsValidEmail(participant.Email))
            throw new InvalidInputException("כתובת המייל אינה תקינה.");
        if (_participantRepo.GetAll().Any(p => p.Id == participant.Id))
            throw new DuplicateEntityException("משתתף", participant.Id.ToString());
        if (_participantRepo.GetAll().Any(p => p.Email == participant.Email))
            throw new DuplicateEntityException("משתתף", participant.Email);
        _participantRepo.Add(participant);
    }

    public void JoinEvent(int participantId, int eventId)
    {
        var participant = _participantRepo.GetById(participantId) ?? throw new NotFoundException("משתתף", participantId);
        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        if (!ev.ParticipantIds.Contains(participantId))
        {
            ev.ParticipantIds.Add(participantId);
            _eventRepo.Update(ev);
        }
    }

    public void AddParticipantToEvent(Participant participant, int eventId)
    {
        if (string.IsNullOrWhiteSpace(participant.Name))
            throw new InvalidInputException("שם המשתתף הוא שדה חובה.");
        if (string.IsNullOrWhiteSpace(participant.Email))
            throw new InvalidInputException("כתובת המייל היא שדה חובה.");
        if (!IsValidEmail(participant.Email))
            throw new InvalidInputException("כתובת המייל אינה תקינה.");

        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        // בדיקת כפילות מייל — גם בנתיב זה
        if (_participantRepo.GetAll().Any(p => p.Email == participant.Email))
            throw new DuplicateEntityException("משתתף", participant.Email);
        if (_participantRepo.GetAll().Any(p => p.Id == participant.Id))
            throw new DuplicateEntityException("משתתף", participant.Id.ToString());

        _participantRepo.Add(participant);

        if (!ev.ParticipantIds.Contains(participant.Id))
        {
            ev.ParticipantIds.Add(participant.Id);
            _eventRepo.Update(ev);
        }
    }

    public void UpdateNotificationPreferences(int participantId, List<NotificationPreference>? preferences)
    {
        var participant = _participantRepo.GetById(participantId) ?? throw new NotFoundException("משתתף", participantId);

        // null → רשימה ריקה (מבטל את כל ההעדפות)
        participant.MailingPreferences = preferences ?? new List<NotificationPreference>();
        _participantRepo.Update(participant);
    }

    public void ConfirmAttendance(int participantId, bool isAttending)
    {
        var participant = _participantRepo.GetById(participantId) ?? throw new NotFoundException("משתתף", participantId);

        participant.IsAttending = isAttending;
        _participantRepo.Update(participant);
        ParticipantConfirmed?.Invoke(this, new ParticipantConfirmedEventArgs(participant, isAttending));
    }

    public async Task SendInvitationsToUnansweredAsync(int eventId, string invitationLink)
    {
        if (string.IsNullOrWhiteSpace(invitationLink))
            throw new InvalidInputException("קישור ההזמנה לא יכול להיות ריק.");

        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        var tasks = _participantRepo.GetAll()
            .Where(p => ev.ParticipantIds.Contains(p.Id) && p.IsAttending == null)
            .Select(p => _emailService.SendAsync(
                p.Email,
                "הזמנה לאירוע",
                $"שלום {p.Name}, אנא אשר את הגעתך: {invitationLink}"));

        await Task.WhenAll(tasks);
    }

    public async Task NotifyParticipantsByPreferenceAsync(int eventId, NotificationPreference type, string subject, string message)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new InvalidInputException("נושא ההודעה לא יכול להיות ריק.");
        if (string.IsNullOrWhiteSpace(message))
            throw new InvalidInputException("גוף ההודעה לא יכול להיות ריק.");

        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        var tasks = _participantRepo.GetAll()
            .Where(p => ev.ParticipantIds.Contains(p.Id) && p.MailingPreferences.Contains(type))
            .Select(p => _emailService.SendAsync(p.Email, subject, message));

        await Task.WhenAll(tasks);
    }

    public IEnumerable<Participant> GetEventParticipants(int eventId)
    {
        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);
        return _participantRepo.GetAll().Where(p => ev.ParticipantIds.Contains(p.Id));
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch { return false; }
    }
}
