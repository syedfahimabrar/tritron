using System;
using System.Collections.Generic;
using Model;

namespace TritronJudge.Models
{
    public interface IProblemModel
    {
        Problem GetProblem(Guid id);
        IEnumerable<Problem> GetAllProblem();
        void CreateProblem(Problem problem);
        IEnumerable<Problem> GetAllProblemByContest(Guid Id);
        void UpDateProblem(Problem problem);
        void DeleteProblem(Problem problem);
    }
}