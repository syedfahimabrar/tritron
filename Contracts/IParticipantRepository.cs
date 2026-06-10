using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Model;

namespace Contracts
{
    public interface IParticipantRepository
    {
        void Insert(Participant entity);
        void Delete(object id);
        void Delete(Participant entityToDelete);
        void Update(Participant entityToUpdate);
        Participant GetById(object Id);

        IEnumerable<Participant> Get(Expression<Func<Participant, bool>>filter = null,
            Func<IQueryable<Participant>, IOrderedQueryable<Participant>> orderby = null);

        int GetCount(Expression<Func<Participant, bool>> filter = null);

        IEnumerable<Participant> Get(out int total, out int totalDisplay,
            Expression<Func<Participant, bool>> filter = null,
            Func<IQueryable<Participant>, IOrderedQueryable<Participant>> orderby = null,
            int pageIndex = 1, int pageSize = 10);
    }
}