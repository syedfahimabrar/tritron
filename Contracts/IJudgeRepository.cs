using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Model;

namespace Contracts
{
    public interface IJudgeRepository
    {
        void Insert(Judge entity);
        void Delete(object id);
        void Delete(Judge entityToDelete);
        void Update(Judge entityToUpdate);
        Judge GetById(object Id);

        IEnumerable<Judge> Get(Expression<Func<Judge, bool>>filter = null,
            Func<IQueryable<Judge>, IOrderedQueryable<Judge>> orderby = null);

        int GetCount(Expression<Func<Judge, bool>> filter = null);

        IEnumerable<Judge> Get(out int total, out int totalDisplay,
            Expression<Func<Judge, bool>> filter = null,
            Func<IQueryable<Judge>, IOrderedQueryable<Judge>> orderby = null,
            int pageIndex = 1, int pageSize = 10);

        Judge GetByUserName(string UserName);
    }
}