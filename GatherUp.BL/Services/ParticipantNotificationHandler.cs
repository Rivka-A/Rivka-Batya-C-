using GatherUp.BL.Events;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;

namespace GatherUp.BL.Services;

public class ParticipantNotificationHandler
{
    private readonly Participant _participant;
    private readonly IEmailService _emailService;

    public ParticipantNotificationHandler(
        Participant participant,
        IEmailService emailService)
    {
        _participant = participant;
        _emailService = emailService;
    }

    public void Subscribe(PollService pollService, EventService eventService)
    {
        if (_participant.MailingPreferences.Contains(NotificationPreference.PollCreated))
            pollService.PollCreated += OnPollCreated;

        if (_participant.MailingPreferences.Contains(NotificationPreference.EventUpdated))
            eventService.EventUpdated += OnEventUpdated;
    }

    private void OnPollCreated(object? sender, PollCreatedEventArgs e)
    {
        _ = _emailService.SendAsync(
            _participant.Email,
            "סקר חדש נוצר",
            $"שלום {_participant.Name}, נוצר סקר חדש: {e.Poll.Title}. אנא היכנס למערכת להצביע.");
    }

    private void OnEventUpdated(object? sender, EventUpdatedEventArgs e)
    {
        _ = _emailService.SendAsync(
            _participant.Email,
            "עדכון באירוע",
            $"שלום {_participant.Name}, פרטי האירוע עודכנו: {e.ChangeDescription}");
    }
}
