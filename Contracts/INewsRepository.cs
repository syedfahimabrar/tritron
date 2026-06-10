using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Model;

namespace Contracts
{
    public interface INewsRepository
    {
        void Insert(News entity);
        void Delete(object id);
        void Delete(News entityToDelete);
        void Update(News entityToUpdate);
        News GetById(object Id);

        IEnumerable<News> Get(Expression<Func<News, bool>>filter = null,
            Func<IQueryable<News>, IOrderedQueryable<News>> orderby = null);

        int GetCount(Expression<Func<News, bool>> filter = null);

        IEnumerable<News> Get(out int total, out int totalDisplay,
            Expression<Func<News, bool>> filter = null,
            Func<IQueryable<News>, IOrderedQueryable<News>> orderby = null,
            int pageIndex = 1, int pageSize = 10);
    }
}