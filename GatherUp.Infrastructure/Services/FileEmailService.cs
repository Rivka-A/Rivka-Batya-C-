using GatherUp.Core.interfaces;

namespace GatherUp.Infrastructure.Services;

public class FileEmailService : IEmailService
{
    private readonly string _logFilePath;

    public FileEmailService(string logFilePath)
    {
        _logFilePath = logFilePath;
    }

    public async Task SendAsync(string toEmail, string subject, string body)
    {
        var line = $"[{DateTime.Now:dd/MM/yyyy HH:mm}] TO: {toEmail} | SUBJECT: {subject} | BODY: {body}";
        await File.AppendAllTextAsync(_logFilePath, line + Environment.NewLine);
    }
}
