using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Contracts
{
    public interface ISubmissionRepository
    {
        Submission GetSubmissionForProcessing();
        void Insert(Submission entity);
        void Delete(object id);
        void Delete(Submission entityToDelete);
        void Update(Submission entityToUpdate);
        Submission GetById(object Id);

        IEnumerable<Submission> Get(Expression<Func<Submission, bool>> filter = null,
            Func<IQueryable<Submission>, IOrderedQueryable<Submission>> orderby = null);

        int GetCount(Expression<Func<Submission, bool>> filter = null);

        IEnumerable<Submission> Get(out int total, out int totalDisplay,
            Expression<Func<Submission, bool>> filter = null,
            Func<IQueryable<Submission>, IOrderedQueryable<Submission>> orderby = null,
            int pageIndex = 1, int pageSize = 10);

        ICollection<Submission> GetFailedSubmissionForParticipant(string participantId, Guid problemId);
    }
}