using System.Collections.Generic;
using Model;

namespace TritronJudge.Models
{
    public interface IJudgeModel
    {
        ICollection<Judge> GetJudges();
        void CreateJudge(Judge judge);
        Judge GetJudge(string UserName);
    }
}