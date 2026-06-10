using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Contracts;
using Model;

namespace DAL
{
    public class StandingRepository:Repository<Standing>, IStandingRepository
    {
        public StandingRepository(DbContext context)
            :base(context)
        {
        }

        public Standing GetStandingForProcessing(string ParticipantID,Guid ContestID)
        {
            var standing = this.dbSet.Where(c => c.Participant.Id == ParticipantID && c.Contest.Id == ContestID)
                .FirstOrDefault();
            return standing;
        }
    }
}
