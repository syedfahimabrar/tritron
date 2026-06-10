using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DAL;
using Model;

namespace TritronJudge.Models
{
    public class ContestModel : IContestModel
    {
        private ITritronUnitOfWork unitOfWork;

        public ContestModel(ITritronUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public IEnumerable<Contest> GetAllContest()
        {
            return this.unitOfWork.ContestRepository.Get();
        }
        public void CreateContest(Contest contest)
        {
            contest.Id = Guid.NewGuid();
            unitOfWork.ContestRepository.Insert(contest);
            unitOfWork.Save();
        }

        public Contest GetContest(Guid Id)
        {
            return unitOfWork.ContestRepository.GetById(Id);
        }

        public void EditContest(Contest contest)
        {
            this.unitOfWork.ContestRepository.Update(contest);
            this.unitOfWork.Save();
        }

        public void DeleteContest(Contest contest)
        {
            this.unitOfWork.ContestRepository.Delete(contest);
            this.unitOfWork.Save();
        }

        
    }
}