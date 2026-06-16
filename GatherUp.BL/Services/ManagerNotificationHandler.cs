using GatherUp.BL.Events;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;

namespace GatherUp.BL.Services;

public class ManagerNotificationHandler
{
    private readonly IRepository<EventManager> _managerRepo;
    private readonly IEmailService _emailService;
    private readonly List<NotificationPreference> _managerPreferences;
    private readonly int _managerId;

    public ManagerNotificationHandler(
        int managerId,
        List<NotificationPreference> preferences,
        IRepository<EventManager> managerRepo,
        IEmailService emailService)
    {
        _managerId = managerId;
        _managerPreferences = preferences;
        _managerRepo = managerRepo;
        _emailService = emailService;
    }

    public void Subscribe(
        ParticipantService participantService,
        FinanceService financeService,
        PollService pollService)
    {
        if (_managerPreferences.Contains(NotificationPreference.ParticipantConfirmed))
            participantService.ParticipantConfirmed += OnParticipantConfirmed;

        if (_managerPreferences.Contains(NotificationPreference.PaymentReceived))
            financeService.PaymentReceived += OnPaymentReceived;

        if (_managerPreferences.Contains(NotificationPreference.PollAnswered))
            pollService.PollAnswered += OnPollAnswered;
    }

    private void OnParticipantConfirmed(object? sender, ParticipantConfirmedEventArgs e)
    {
        var manager = _managerRepo.GetById(_managerId);
        if (manager == null) return;

        var status = e.IsAttending ? "אישר הגעה" : "דחה הגעה";
        _ = _emailService.SendAsync(
            manager.Email,
            "עדכון אישור הגעה",
            $"{e.Participant.Name} {status} לאירוע.");
    }

    private void OnPaymentReceived(object? sender, PaymentReceivedEventArgs e)
    {
        var manager = _managerRepo.GetById(_managerId);
        if (manager == null) return;

        _ = _emailService.SendAsync(
            manager.Email,
            "עדכון תשלום",
            $"{e.Participant.Name} שילם {e.Amount} ש\"ח.");
    }

    private void OnPollAnswered(object? sender, PollAnsweredEventArgs e)
    {
        var manager = _managerRepo.GetById(_managerId);
        if (manager == null) return;

        _ = _emailService.SendAsync(
            manager.Email,
            "תשובה חדשה בסקר",
            $"משתתף {e.ParticipantId} ענה על סקר {e.PollId}: {e.Answer}");
    }
}
