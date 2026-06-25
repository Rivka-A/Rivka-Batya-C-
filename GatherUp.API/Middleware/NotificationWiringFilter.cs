using GatherUp.BL.Services;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GatherUp.API.Middleware;

/// <summary>
/// Action filter שמחבר את מערכת ההתראות (event handlers) לפני כל פעולה.
/// כך כל POST/PUT שמשנה נתונים גם שולח מיילים אוטומטיים.
/// </summary>
public class NotificationWiringFilter : IActionFilter
{
    private readonly NotificationWiringService _wiring;
    private readonly ParticipantService _participantService;
    private readonly FinanceService _financeService;
    private readonly PollService _pollService;
    private readonly EventService _eventService;

    public NotificationWiringFilter(
        NotificationWiringService wiring,
        ParticipantService participantService,
        FinanceService financeService,
        PollService pollService,
        EventService eventService)
    {
        _wiring = wiring;
        _participantService = participantService;
        _financeService = financeService;
        _pollService = pollService;
        _eventService = eventService;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _wiring.Wire(_participantService, _financeService, _pollService, _eventService);
    }

    public void OnActionExecuted(ActionExecutedContext context) { }
}
