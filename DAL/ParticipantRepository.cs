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
    public class ParticipantRepository:Repository<Participant>, IParticipantRepository
    {
        public ParticipantRepository(DbContext context)
            : base(context)
        {

        }
    }
}
