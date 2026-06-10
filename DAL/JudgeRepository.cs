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
    public class JudgeRepository:Repository<Judge>, IJudgeRepository
    {
        public JudgeRepository(DbContext context)
            : base(context)
        {

        }

        public Judge GetByUserName(string UserName)
        {
            return dbSet.Find(UserName);
        }
    }
}
