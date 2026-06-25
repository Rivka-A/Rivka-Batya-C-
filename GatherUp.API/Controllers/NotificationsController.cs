using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GatherUp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationsController : ControllerBase
{
    private readonly IWebHostEnvironment _env;

    public NotificationsController(IWebHostEnvironment env)
    {
        _env = env;
    }

    /// <summary>
    /// מחזיר את רשימת ה-"מיילים" שנשלחו (מהלוג הפנימי).
    /// מסונן לפי המייל של המשתמש המחובר.
    /// </summary>
    [HttpGet("my")]
    public IActionResult GetMyNotifications()
    {
        var userEmail = User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value
                     ?? string.Empty;
        // שם ה-claim של המייל לא קיים בטוקן — נשתמש בשם
        var userName  = User.FindFirst(System.Security.Claims.ClaimTypes.Name)?.Value
                     ?? string.Empty;

        var logPath = Path.Combine(_env.ContentRootPath, "emails.log");
        if (!System.IO.File.Exists(logPath))
            return Ok(Array.Empty<object>());

        var lines = System.IO.File.ReadAllLines(logPath)
            .Where(l => l.Contains($"TO: {userEmail}") || l.Contains($"TO: {userName}"))
            .Reverse()
            .Take(50)
            .Select(ParseLogLine)
            .Where(n => n != null)
            .ToList();

        return Ok(lines);
    }

    /// <summary>
    /// מחזיר את כל ההתראות (למנהל בלבד).
    /// </summary>
    [Authorize(Roles = "Manager")]
    [HttpGet("all")]
    public IActionResult GetAllNotifications()
    {
        var logPath = Path.Combine(_env.ContentRootPath, "emails.log");
        if (!System.IO.File.Exists(logPath))
            return Ok(Array.Empty<object>());

        var lines = System.IO.File.ReadAllLines(logPath)
            .Reverse()
            .Take(100)
            .Select(ParseLogLine)
            .Where(n => n != null)
            .ToList();

        return Ok(lines);
    }

    private static object? ParseLogLine(string line)
    {
        try
        {
            // פורמט: [dd/MM/yyyy HH:mm] TO: xxx | SUBJECT: xxx | BODY: xxx
            var dateEnd = line.IndexOf(']');
            if (dateEnd < 0) return null;
            var date    = line[1..dateEnd];
            var rest    = line[(dateEnd + 2)..];
            var parts   = rest.Split(" | ");
            var to      = parts.Length > 0 ? parts[0].Replace("TO: ", "").Trim() : "";
            var subject = parts.Length > 1 ? parts[1].Replace("SUBJECT: ", "").Trim() : "";
            var body    = parts.Length > 2 ? parts[2].Replace("BODY: ", "").Trim() : "";
            return new { date, to, subject, body };
        }
        catch { return null; }
    }
}
