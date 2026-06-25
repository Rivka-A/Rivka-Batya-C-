using GatherUp.Core.DO;
using GatherUp.Core.Exceptions;
using GatherUp.Core.interfaces;

namespace GatherUp.BL.Services;

public class UserService
{
    private readonly IRepository<EventManager> _managerRepo;
    private readonly IRepository<EventHost> _hostRepo;
    private readonly IRepository<Participant> _participantRepo;

    public UserService(
        IRepository<EventManager> managerRepo,
        IRepository<EventHost> hostRepo,
        IRepository<Participant> participantRepo)
    {
        _managerRepo = managerRepo;
        _hostRepo = hostRepo;
        _participantRepo = participantRepo;
    }

    public Person? Login(string email, string password)
    {
        Person? user = _managerRepo.GetAll().FirstOrDefault(m => m.Email == email && m.Name == password)
                    ?? _hostRepo.GetAll().FirstOrDefault(h => h.Email == email && h.Name == password)
                    ?? (Person?)_participantRepo.GetAll().FirstOrDefault(p => p.Email == email && p.Name == password);

        return user;
    }

    public void RegisterManager(int id, string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            throw new InvalidInputException("שם ואימייל הם שדות חובה.");
        if (!IsValidEmail(email))
            throw new InvalidInputException("כתובת המייל אינה תקינה.");
        if (id <= 0)
            throw new InvalidInputException("המזהה חייב להיות מספר חיובי.");
        if (_managerRepo.GetAll().Any(m => m.Id == id))
            throw new DuplicateEntityException("מנהל", id.ToString());
        if (_managerRepo.GetAll().Any(m => m.Email == email))
            throw new DuplicateEntityException("מנהל", email);

        _managerRepo.Add(new EventManager { Id = id, Name = name, Email = email });
    }

    public void RegisterHost(int id, string name, string email)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            throw new InvalidInputException("שם ואימייל הם שדות חובה.");
        if (!IsValidEmail(email))
            throw new InvalidInputException("כתובת המייל אינה תקינה.");
        if (id <= 0)
            throw new InvalidInputException("המזהה חייב להיות מספר חיובי.");
        if (_hostRepo.GetAll().Any(h => h.Id == id))
            throw new DuplicateEntityException("מארח", id.ToString());
        if (_hostRepo.GetAll().Any(h => h.Email == email))
            throw new DuplicateEntityException("מארח", email);

        _hostRepo.Add(new EventHost { Id = id, Name = name, Email = email });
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

    public string GetUserRoleInEvent(int userId, Core.DO.Event ev)
    {
        if (ev.ManagerId == userId) return "Manager";
        if (ev.HostId == userId) return "Host";
        if (ev.ParticipantIds.Any(id => id == userId)) return "Participant";
        return "None";
    }
}
