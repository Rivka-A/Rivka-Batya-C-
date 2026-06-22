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

    public void AddParticipantToEvent(Participant participant, int eventId)
    {
        if (string.IsNullOrWhiteSpace(participant.Name) || string.IsNullOrWhiteSpace(participant.Email))
            throw new InvalidInputException("שם ואימייל של המשתתף הם שדות חובה.");

        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        _participantRepo.Add(participant);

        if (!ev.ParticipantIds.Contains(participant.Id))
        {
            ev.ParticipantIds.Add(participant.Id);
            _eventRepo.Update(ev);
        }
    }

    public void UpdateNotificationPreferences(int participantId, List<NotificationPreference> preferences)
    {
        var participant = _participantRepo.GetById(participantId) ?? throw new NotFoundException("משתתף", participantId);

        participant.MailingPreferences = preferences;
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
        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        var tasks = _participantRepo.GetAll()
            .Where(p => ev.ParticipantIds.Contains(p.Id) && p.MailingPreferences.Contains(type))
            .Select(p => _emailService.SendAsync(p.Email, subject, message));

        await Task.WhenAll(tasks);
    }

    public IEnumerable<Participant> GetEventParticipants(int eventId)
    {
        var ev = _eventRepo.GetById(eventId);
        if (ev == null) return Enumerable.Empty<Participant>();

        return _participantRepo.GetAll()
            .Where(p => ev.ParticipantIds.Contains(p.Id));
    }
}
