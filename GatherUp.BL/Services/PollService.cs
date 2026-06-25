using GatherUp.BL.Events;
using GatherUp.Core.DO;
using GatherUp.Core.Exceptions;
using GatherUp.Core.interfaces;

namespace GatherUp.BL.Services;

public class PollResult
{
    public int QuestionId { get; init; }
    public string QuestionText { get; init; } = string.Empty;
    public Dictionary<string, double> PercentageByOption { get; init; } = new();
}

public class PollService
{
    private readonly IRepository<Poll> _pollRepo;
    private readonly IRepository<Event> _eventRepo;

    public event EventHandler<PollCreatedEventArgs>? PollCreated;
    public event EventHandler<PollAnsweredEventArgs>? PollAnswered;

    public PollService(
        IRepository<Poll> pollRepo,
        IRepository<Event> eventRepo)
    {
        _pollRepo = pollRepo;
        _eventRepo = eventRepo;
    }

    public void CreatePoll(int eventId, string title, string? description, List<PollQuestion> questions)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new InvalidInputException("כותרת הסקר אינה יכולה להיות ריקה.");
        if (questions == null || questions.Count == 0)
            throw new InvalidInputException("סקר חייב להכיל לפחות שאלה אחת.");

        // ולידציה של כל שאלה
        foreach (var q in questions)
        {
            if (string.IsNullOrWhiteSpace(q.QuestionText))
                throw new InvalidInputException("טקסט השאלה לא יכול להיות ריק.");
            if (q.Options == null || q.Options.Count < 2)
                throw new InvalidInputException($"שאלה '{q.QuestionText}' חייבת להכיל לפחות 2 אפשרויות.");
            if (q.Options.Any(string.IsNullOrWhiteSpace))
                throw new InvalidInputException($"אפשרויות בשאלה '{q.QuestionText}' לא יכולות להיות ריקות.");
        }

        var ev = _eventRepo.GetById(eventId) ?? throw new NotFoundException("אירוע", eventId);

        // ID בטוח — לא נסמך רק על Max
        int newId = _pollRepo.GetAll().Any() ? _pollRepo.GetAll().Max(p => p.Id) + 1 : 1;

        var poll = new Poll
        {
            Id = newId,
            Title = title,
            Description = description,
            Questions = questions
        };

        _pollRepo.Add(poll);
        ev.PollIds.Add(poll.Id);
        _eventRepo.Update(ev);
        PollCreated?.Invoke(this, new PollCreatedEventArgs(poll));
    }

    public void SubmitVote(int pollId, int questionId, int participantId, string answer)
    {
        if (string.IsNullOrWhiteSpace(answer))
            throw new InvalidInputException("התשובה לא יכולה להיות ריקה.");

        var poll = _pollRepo.GetById(pollId) ?? throw new NotFoundException("סקר", pollId);

        var question = poll.Questions.FirstOrDefault(q => q.Id == questionId)
            ?? throw new NotFoundException("שאלה", questionId);

        if (!question.Options.Contains(answer))
            throw new InvalidInputException($"התשובה '{answer}' אינה אופציה חוקית בשאלה זו.");

        // כל משתתף רשאי להצביע פעם אחת — אם הצביע כבר, מעדכן
        var existing = question.ParticipantResponses.FirstOrDefault(r => r.ParticipantId == participantId);
        if (existing != null)
            existing.Answer = answer;
        else
            question.ParticipantResponses.Add(new ParticipantResponse { ParticipantId = participantId, Answer = answer });

        _pollRepo.Update(poll);
        PollAnswered?.Invoke(this, new PollAnsweredEventArgs(pollId, participantId, answer));
    }

    public IEnumerable<PollResult> GetPollResults(int pollId)
    {
        var poll = _pollRepo.GetById(pollId) ?? throw new NotFoundException("סקר", pollId);

        return poll.Questions.Select(q =>
        {
            var total = q.ParticipantResponses.Count;
            return new PollResult
            {
                QuestionId = q.Id,
                QuestionText = q.QuestionText,
                PercentageByOption = q.Options.ToDictionary(
                    opt => opt,
                    opt => total == 0 ? 0.0 :
                        Math.Round(q.ParticipantResponses.Count(r => r.Answer == opt) * 100.0 / total, 1))
            };
        });
    }

    public bool PollExistsInEvent(int eventId, int pollId) =>
        _eventRepo.GetById(eventId)?.PollIds.Any(id => id == pollId) ?? false;
}
