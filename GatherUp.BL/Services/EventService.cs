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
        if (newEvent.Id <= 0)
            throw new InvalidInputException("מזהה האירוע חייב להיות מספר חיובי.");
        if (_eventRepo.GetAll().Any(e => e.Id == newEvent.Id))
            throw new DuplicateEntityException("אירוע", newEvent.Id.ToString());
        if (newEvent.Date < DateTime.Today)
            throw new InvalidInputException("תאריך האירוע לא יכול להיות בעבר.");
        // הערה: ManagerId נאכף ע"י ה-controller מתוך ה-JWT — לא בודקים כאן

        _eventRepo.Add(newEvent);
    }

    public void UpdateEvent(Event updatedEvent, string changeDescription)
    {
        if (_eventRepo.GetById(updatedEvent.Id) is null)
            throw new NotFoundException("אירוע", updatedEvent.Id);
        if (string.IsNullOrWhiteSpace(changeDescription))
            throw new InvalidInputException("יש לספק תיאור של השינוי.");
        if (string.IsNullOrWhiteSpace(updatedEvent.Title))
            throw new InvalidInputException("כותרת האירוע אינה יכולה להיות ריקה.");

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
        if (string.IsNullOrWhiteSpace(subject))
            throw new InvalidInputException("נושא ההודעה לא יכול להיות ריק.");
        if (string.IsNullOrWhiteSpace(message))
            throw new InvalidInputException("גוף ההודעה לא יכול להיות ריק.");

        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        var tasks = _participantRepo.GetAll()
            .Where(p => ev.ParticipantIds.Contains(p.Id))
            .Select(p => _emailService.SendAsync(p.Email, subject, message));

        await Task.WhenAll(tasks);
    }

    public async Task SendHostInvitationAsync(int eventId, string invitationContent)
    {
        if (string.IsNullOrWhiteSpace(invitationContent))
            throw new InvalidInputException("תוכן ההזמנה לא יכול להיות ריק.");

        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);
        if (ev.HostId <= 0)
            throw new InvalidInputException("לאירוע זה לא הוגדר מארח.");
        var host = _hostRepo.GetById(ev.HostId) ?? throw new NotFoundException("מארח", ev.HostId);

        await _emailService.SendAsync(host.Email, "הזמנה לאירוע", invitationContent);
    }
}
