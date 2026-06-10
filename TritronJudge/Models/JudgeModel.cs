using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using DAL;
using Model;

namespace TritronJudge.Models
{
    public class JudgeModel : IJudgeModel
    {
        public ITritronUnitOfWork _UnitOfWork;
        public JudgeModel(ITritronUnitOfWork unitOfWork)
        {
            this._UnitOfWork = unitOfWork;
        }

        public ICollection<Judge> GetJudges()
        {
            return this._UnitOfWork.JudgeRepository.Get().ToList();
        }

        public Judge GetJudge(string UserName)
        {
            return this._UnitOfWork.JudgeRepository.GetByUserName(UserName);
        }

        public void CreateJudge(Judge judge)
        {
            this._UnitOfWork.JudgeRepository.Insert(judge);
            this._UnitOfWork.Save();
        }
    }
}