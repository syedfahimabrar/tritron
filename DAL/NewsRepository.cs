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
    public class NewsRepository:Repository<News>, INewsRepository
    {
        public NewsRepository(DbContext context)
            : base(context)
        {

        }
    }
}
