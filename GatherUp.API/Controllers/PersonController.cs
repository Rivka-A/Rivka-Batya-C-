using GatherUp.BL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GatherUp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase
{
    private readonly UserService _userService;

    public PersonController(UserService userService)
    {
        _userService = userService;
    }

    [AllowAnonymous]
    [HttpPost("manager")]
    public IActionResult RegisterManager([FromBody] RegisterPersonRequest request)
    {
        _userService.RegisterManager(request.Id, request.Name, request.Email);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("host")]
    public IActionResult RegisterHost([FromBody] RegisterPersonRequest request)
    {
        _userService.RegisterHost(request.Id, request.Name, request.Email);
        return NoContent();
    }

    [Authorize]
    [HttpGet("{userId}/role-in-event/{eventId}")]
    public IActionResult GetRoleInEvent(int userId, int eventId,
        [FromServices] EventService eventService)
    {
        var ev = eventService.GetEvent(eventId);
        if (ev is null) return NotFound("אירוע לא נמצא.");

        var role = _userService.GetUserRoleInEvent(userId, ev);
        return Ok(role);
    }
}

public record RegisterPersonRequest(int Id, string Name, string Email);
