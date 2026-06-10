using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DAL;
using Microsoft.Ajax.Utilities;
using Model;

namespace TritronJudge.Models
{
    public class ProblemModel : IProblemModel
    {
        private ITritronUnitOfWork unitOfWork;

        public ProblemModel(ITritronUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }


        public Problem GetProblem(Guid id)
        {
            return this.unitOfWork.ProblemRepository.GetById(id);
        }

        public IEnumerable<Problem> GetAllProblem()
        {
            return unitOfWork.ProblemRepository.Get();
        }

        public IEnumerable<Problem> GetAllProblemByContest(Guid Id)
        {

            return unitOfWork.ProblemRepository.Get().Where(x => x.Contest_Id == Id);
        }

        public void CreateProblem(Problem problem)
        {
            problem.Id = Guid.NewGuid();
            this.unitOfWork.ProblemRepository.Insert(problem);
            unitOfWork.Save();
        }

        public void UpDateProblem(Problem problem)
        {
            this.unitOfWork.ProblemRepository.Update(problem);
            this.unitOfWork.Save();
        }

        public void DeleteProblem(Problem problem)
        {
            this.unitOfWork.ProblemRepository.Delete(problem);
            this.unitOfWork.Save();
        }
    }
}