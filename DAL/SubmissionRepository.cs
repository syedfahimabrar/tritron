using Contracts;
using Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace DAL
{
    public class SubmissionRepository : Repository<Submission>, ISubmissionRepository
    {
        public SubmissionRepository(DbContext context)
            : base(context)
        {
        }
        public Submission GetSubmissionForProcessing()
        {
            Submission submission = dbSet
                    .Where(x => !x.IsProcessed && !x.IsProcessing)
                    .OrderBy(x => x.SubmissionTime)
                    .Include(x => x.Problem)
                    .Include(a => a.Contest)
                    .Include(c => c.Participant)
                    .FirstOrDefault();

            return submission;
        }

        public ICollection<Submission> GetFailedSubmissionForParticipant(string participantId, Guid problemId)
        {
            string accept = "Accepted";
            string dup = "Duplicate";
            ICollection<Submission> Submissions = dbSet
                .Where(x => x.IsContestTime &&
                            x.Problem.Id == problemId &&
                            x.Participant.Id == participantId &&
                            (!x.CompilerComment.Equals(accept) &&
                             !x.CompilerComment.Equals(dup))).ToList();
            return Submissions;
        }
    }
}
