using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Model;

namespace Contracts
{
    public interface IProblemRepository
    {
        void Insert(Problem entity);
        void Delete(Object Id);
        void Delete(Problem entityToDelete);
        void Update(Problem entityToUpdate);
        Problem GetById(object Id);

        IEnumerable<Problem> Get(Expression<Func<Problem, bool>>filter = null,
            Func<IQueryable<Problem>, IOrderedQueryable<Problem>> orderby = null);

        int GetCount(Expression<Func<Problem, bool>> filter = null);

        IEnumerable<Problem> Get(out int total, out int totalDisplay,
            Expression<Func<Problem, bool>> filter = null,
            Func<IQueryable<Problem>, IOrderedQueryable<Problem>> orderby = null,
            int pageIndex = 1, int pageSize = 10);

        
    }
}