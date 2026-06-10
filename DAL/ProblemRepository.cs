using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contracts;
using Model;

namespace DAL
{
    public class ProblemRepository:Repository<Problem>, IProblemRepository
    {
        public ProblemRepository(DbContext context)
            : base(context)
        {

        }
        
    }
}
