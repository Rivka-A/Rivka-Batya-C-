using GatherUp.Core.DO;

namespace GatherUp.BL.Events;

public class ParticipantConfirmedEventArgs : EventArgs
{
    public Participant Participant { get; }
    public bool IsAttending { get; }
    public ParticipantConfirmedEventArgs(Participant participant, bool isAttending)
    {
        Participant = participant;
        IsAttending = isAttending;
    }
}

public class PaymentReceivedEventArgs : EventArgs
{
    public Participant Participant { get; }
    public decimal Amount { get; }
    public PaymentReceivedEventArgs(Participant participant, decimal amount)
    {
        Participant = participant;
        Amount = amount;
    }
}

public class PollAnsweredEventArgs : EventArgs
{
    public int PollId { get; }
    public int ParticipantId { get; }
    public string Answer { get; }
    public PollAnsweredEventArgs(int pollId, int participantId, string answer)
    {
        PollId = pollId;
        ParticipantId = participantId;
        Answer = answer;
    }
}

public class PollCreatedEventArgs : EventArgs
{
    public Poll Poll { get; }
    public PollCreatedEventArgs(Poll poll) => Poll = poll;
}

public class EventUpdatedEventArgs : EventArgs
{
    public Event UpdatedEvent { get; }
    public string ChangeDescription { get; }
    public EventUpdatedEventArgs(Event updatedEvent, string changeDescription)
    {
        UpdatedEvent = updatedEvent;
        ChangeDescription = changeDescription;
    }
}
