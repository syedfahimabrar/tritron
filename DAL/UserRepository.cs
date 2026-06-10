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
    public class UserRepository:Repository<User>, IUserRepository
    {
        public UserRepository(DbContext context)
            :base(context)
        {
            
        }

        public User getByUserName(string UserName)
        {
            return this.dbSet.Find(UserName);
        }
    }
}
