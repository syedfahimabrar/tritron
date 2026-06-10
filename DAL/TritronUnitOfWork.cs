using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contracts;

namespace DAL
{
    public class TritronUnitOfWork:IDisposable, ITritronUnitOfWork
    {
        private AppContext context;

        public TritronUnitOfWork(AppContext context)
        {
            this.context = context;
            this.context.Configuration.ProxyCreationEnabled = false;
            this.UserRepository = new UserRepository(context);
            this.ContestRepository = new ContestRepository(context);
            this.ProblemRepository = new ProblemRepository(context);
            this.JudgeRepository = new JudgeRepository(context);
            this.SubmissionRepository = new SubmissionRepository(context);
            this.ParticipantRepository = new ParticipantRepository(context);
            this.StandingRepository  = new StandingRepository(context);
            this.NewsRepository = new NewsRepository(context);
        }
        public IUserRepository UserRepository { get; private set; }
        public IProblemRepository ProblemRepository { get; private set; }
        public IContestRepository ContestRepository { get; private set; }
        public IJudgeRepository JudgeRepository { get; private set; }
        public ISubmissionRepository SubmissionRepository { get; private set; }
        public IParticipantRepository ParticipantRepository { get; private set; }
        public IStandingRepository StandingRepository { get; private set; }
        public INewsRepository NewsRepository { get; private set; }
        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        public void Save()
        {
            this.context.SaveChanges();
        }
    }
}
