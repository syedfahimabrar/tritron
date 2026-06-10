using Contracts;

namespace DAL
{
    public interface ITritronUnitOfWork
    {
        IUserRepository UserRepository { get; }
        IContestRepository ContestRepository { get; }
        IProblemRepository ProblemRepository { get; }
        IJudgeRepository JudgeRepository { get; }
        ISubmissionRepository SubmissionRepository { get; }
        IParticipantRepository ParticipantRepository { get; }
        IStandingRepository StandingRepository { get; }
        INewsRepository NewsRepository { get; }
        void Dispose();
        void Save();
    }
}