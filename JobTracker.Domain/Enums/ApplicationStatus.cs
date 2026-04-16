namespace JobTracker.Domain.Enums;

public enum ApplicationStatus
{
    Applied,
    TestSent,
    TestCompleted,
    InterviewScheduled,
    VideoInterview,
    WaitingResponse,
    Rejected,
    Offer,
    FollowUpSent
}