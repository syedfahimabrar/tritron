using System;
using System.Collections.Generic;
using Model;

namespace TritronJudge.Models
{
    public interface IContestModel
    {
        IEnumerable<Contest> GetAllContest();
        void CreateContest(Contest contest);
        void EditContest(Contest contest);
        Contest GetContest(Guid Id);
        void DeleteContest(Contest contest);
    }
}