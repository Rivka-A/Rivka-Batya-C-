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

        if (_managerRepo.GetAll().Any(m => m.Email == email))
            throw new DuplicateEntityException("מנהל", email);

        _managerRepo.Add(new EventManager { Id = id, Name = name, Email = email });
    }

    public string GetUserRoleInEvent(int userId, Core.DO.Event ev)
    {
        if (ev.ManagerId == userId) return "Manager";
        if (ev.HostId == userId) return "Host";
        if (ev.ParticipantIds.Any(id => id == userId)) return "Participant";
        return "None";
    }
}
