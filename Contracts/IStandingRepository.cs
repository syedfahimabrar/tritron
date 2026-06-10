using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Model;

namespace Contracts
{
    public interface IStandingRepository
    {
        void Insert(Standing entity);
        void Delete(object id);
        void Delete(Standing entityToDelete);
        void Update(Standing entityToUpdate);
        Standing GetById(object Id);
        Standing GetStandingForProcessing(string ParticipantID, Guid ContestID);

        IEnumerable<Standing> Get(Expression<Func<Standing, bool>>filter = null,
            Func<IQueryable<Standing>, IOrderedQueryable<Standing>> orderby = null);

        int GetCount(Expression<Func<Standing, bool>> filter = null);

        IEnumerable<Standing> Get(out int total, out int totalDisplay,
            Expression<Func<Standing, bool>> filter = null,
            Func<IQueryable<Standing>, IOrderedQueryable<Standing>> orderby = null,
            int pageIndex = 1, int pageSize = 10);
    }
}