using Contracts;
using Model;
using System.Data.Entity;

namespace DAL
{
    public class ContestRepository : Repository<Contest>, IContestRepository
    {
        public ContestRepository(DbContext context)
            : base(context)
        {

        }
    }
}
