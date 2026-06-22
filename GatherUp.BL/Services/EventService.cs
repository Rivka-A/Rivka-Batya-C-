using GatherUp.BL.Events;
using GatherUp.Core.DO;
using GatherUp.Core.Exceptions;
using GatherUp.Core.interfaces;

namespace GatherUp.BL.Services;

public class EventService
{
    private readonly IRepository<Event> _eventRepo;
    private readonly IRepository<Participant> _participantRepo;
    private readonly IRepository<EventManager> _managerRepo;
    private readonly IRepository<EventHost> _hostRepo;
    private readonly IEmailService _emailService;

    public event EventHandler<EventUpdatedEventArgs>? EventUpdated;

    public EventService(
        IRepository<Event> eventRepo,
        IRepository<Participant> participantRepo,
        IRepository<EventManager> managerRepo,
        IRepository<EventHost> hostRepo,
        IEmailService emailService)
    {
        _eventRepo = eventRepo;
        _participantRepo = participantRepo;
        _managerRepo = managerRepo;
        _hostRepo = hostRepo;
        _emailService = emailService;
    }

    public void CreateEvent(Event newEvent)
    {
        if (string.IsNullOrWhiteSpace(newEvent.Title))
            throw new InvalidInputException("כותרת האירוע אינה יכולה להיות ריקה.");

        _eventRepo.Add(newEvent);
    }

    public void UpdateEvent(Event updatedEvent, string changeDescription)
    {
        if (_eventRepo.GetById(updatedEvent.Id) is null)
            throw new NotFoundException("אירוע", updatedEvent.Id);

        _eventRepo.Update(updatedEvent);
        EventUpdated?.Invoke(this, new EventUpdatedEventArgs(updatedEvent, changeDescription));
    }

    public IEnumerable<Event> GetEventsAsManager(int managerId) =>
        _eventRepo.GetAll().Where(e => e.ManagerId == managerId);

    public IEnumerable<Event> GetEventsAsParticipant(int participantId) =>
        _eventRepo.GetAll().Where(e => e.ParticipantIds.Contains(participantId));

    public IEnumerable<Event> GetEventsAsHost(int hostId) =>
        _eventRepo.GetAll().Where(e => e.HostId == hostId);

    public Event? GetEvent(int eventId) =>
        _eventRepo.GetById(eventId);

    public async Task NotifyAllParticipantsAsync(int eventId, string subject, string message)
    {
        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        var tasks = _participantRepo.GetAll()
            .Where(p => ev.ParticipantIds.Contains(p.Id))
            .Select(p => _emailService.SendAsync(p.Email, subject, message));

        await Task.WhenAll(tasks);
    }

    public async Task SendHostInvitationAsync(int eventId, string invitationContent)
    {
        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);
        var host = _hostRepo.GetById(ev.HostId) ?? throw new NotFoundException("מארח", ev.HostId);

        await _emailService.SendAsync(host.Email, "הזמנה לאירוע", invitationContent);
    }
}
