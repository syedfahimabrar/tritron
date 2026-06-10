using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Model;

namespace Contracts
{
    public interface IContestRepository
    {
        void Insert(Contest entity);
        void Delete(Object Id);
        void Delete(Contest entityToDelete);
        void Update(Contest entityToUpdate);
        Contest GetById(object Id);

        IEnumerable<Contest> Get(Expression<Func<Contest, bool>>filter = null,
            Func<IQueryable<Contest>, IOrderedQueryable<Contest>> orderby = null);

        int GetCount(Expression<Func<Contest, bool>> filter = null);

        IEnumerable<Contest> Get(out int total, out int totalDisplay,
            Expression<Func<Contest, bool>> filter = null,
            Func<IQueryable<Contest>, IOrderedQueryable<Contest>> orderby = null,
            int pageIndex = 1, int pageSize = 10);
    }
}