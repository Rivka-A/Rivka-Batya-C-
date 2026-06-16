using GatherUp.BL.Events;
using GatherUp.Core.DO;
using GatherUp.Core.interfaces;

namespace GatherUp.BL.Services;

public class PollResult
{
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
        var poll = new Poll
        {
            Id = _pollRepo.GetAll().Any() ? _pollRepo.GetAll().Max(p => p.Id) + 1 : 1,
            Title = title,
            Description = description,
            Questions = questions
        };

        _pollRepo.Add(poll);

        var ev = _eventRepo.GetById(eventId);
        if (ev != null)
        {
            ev.PollIds.Add(poll.Id);
            _eventRepo.Update(ev);
        }

        PollCreated?.Invoke(this, new PollCreatedEventArgs(poll));
    }

    public void SubmitVote(int pollId, int questionId, int participantId, string answer)
    {
        var poll = _pollRepo.GetById(pollId);
        if (poll == null) return;

        var question = poll.Questions.FirstOrDefault(q => q.Id == questionId);
        if (question == null || !question.Options.Contains(answer)) return;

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
        var poll = _pollRepo.GetById(pollId);
        if (poll == null) return [];

        return poll.Questions.Select(q =>
        {
            var total = q.ParticipantResponses.Count;
            return new PollResult
            {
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
