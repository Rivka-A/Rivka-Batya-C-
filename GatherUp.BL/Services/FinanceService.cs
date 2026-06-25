using GatherUp.BL.Events;
using GatherUp.Core.DO;
using GatherUp.Core.Exceptions;
using GatherUp.Core.interfaces;

namespace GatherUp.BL.Services;

public class FinanceSummary
{
    public IEnumerable<Participant> PaidParticipants { get; init; } = [];
    public decimal TotalIncome { get; init; }
    public IEnumerable<VendorAllocation> Vendors { get; init; } = [];
    public decimal TotalExpenses { get; init; }
    public decimal Balance => TotalIncome - TotalExpenses;
}

public class FinanceService
{
    private readonly IRepository<Participant> _participantRepo;
    private readonly IRepository<VendorAllocation> _vendorRepo;
    private readonly IRepository<Event> _eventRepo;
    private readonly IEmailService _emailService;

    public event EventHandler<PaymentReceivedEventArgs>? PaymentReceived;

    public FinanceService(
        IRepository<Participant> participantRepo,
        IRepository<VendorAllocation> vendorRepo,
        IRepository<Event> eventRepo,
        IEmailService emailService)
    {
        _participantRepo = participantRepo;
        _vendorRepo = vendorRepo;
        _eventRepo = eventRepo;
        _emailService = emailService;
    }

    public void RegisterPayment(int participantId, decimal amount)
    {
        if (amount <= 0)
            throw new InvalidInputException("סכום התשלום חייב להיות גדול מאפס.");
        if (amount > 1_000_000)
            throw new InvalidInputException("סכום התשלום חורג מהמגבלה המותרת.");

        var participant = _participantRepo.GetById(participantId) ?? throw new NotFoundException("משתתף", participantId);

        participant.HasPaid = true;
        participant.AmountContributed += amount;
        _participantRepo.Update(participant);
        PaymentReceived?.Invoke(this, new PaymentReceivedEventArgs(participant, amount));
    }

    public void AddVendorDebt(int vendorId, decimal amount)
    {
        if (amount <= 0)
            throw new InvalidInputException("סכום החוב חייב להיות גדול מאפס.");
        if (amount > 10_000_000)
            throw new InvalidInputException("סכום החוב חורג מהמגבלה המותרת.");

        var vendor = _vendorRepo.GetById(vendorId) ?? throw new NotFoundException("ספק", vendorId);

        vendor.AmountOwed += amount;
        _vendorRepo.Update(vendor);
    }

    public FinanceSummary GetFinanceSummary(int eventId)
    {
        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        var paidParticipants = _participantRepo.GetAll()
            .Where(p => ev.ParticipantIds.Contains(p.Id) && p.HasPaid)
            .ToList();

        var vendors = _vendorRepo.GetAll()
            .Where(v => ev.VendorIds.Contains(v.Id))
            .ToList();

        return new FinanceSummary
        {
            PaidParticipants = paidParticipants,
            TotalIncome = paidParticipants.Sum(p => p.AmountContributed),
            Vendors = vendors,
            TotalExpenses = vendors.Sum(v => v.AmountOwed)
        };
    }

    public IEnumerable<(string ReceiptNumber, decimal Amount)> GetAllReceiptsSorted(int eventId)
    {
        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        return _vendorRepo.GetAll()
            .Where(v => ev.VendorIds.Contains(v.Id))
            .SelectMany(v => v.Receipts)
            .OrderByDescending(r => r.Date)
            .Select(r => (r.ReceiptNumber, r.Amount));
    }

    public async Task SendPaymentRemindersAsync(int eventId, string bankDetails)
    {
        if (string.IsNullOrWhiteSpace(bankDetails))
            throw new InvalidInputException("פרטי חשבון הבנק לא יכולים להיות ריקים.");

        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        var tasks = _participantRepo.GetAll()
            .Where(p => ev.ParticipantIds.Contains(p.Id) && !p.HasPaid && p.IsAttending == true)
            .Select(p => _emailService.SendAsync(
                p.Email,
                "תזכורת לתשלום",
                $"שלום {p.Name}, אנא העבר את תשלומך. פרטי חשבון: {bankDetails}"));

        await Task.WhenAll(tasks);
    }
}
