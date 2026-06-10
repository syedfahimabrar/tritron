using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Results;
using AutoMapper;
using DAL;
using Elmah.ContentSyndication;
using Model;
using TritronJudge.DTOS;
using TritronJudge.Models;

namespace TritronJudge.Controllers.API
{
    //api added 
    public class ContestController : ApiController
    {
        private IContestModel _model;
        private ITritronUnitOfWork unitOfWork;
        private AppContext context;
        public ContestController()
        {
            this._model = new ContestModel(new TritronUnitOfWork(new AppContext()));
            this.unitOfWork = new TritronUnitOfWork(new AppContext());
            this.context = new AppContext();
        }

        //get /api/contest
        public IEnumerable<ContestDto> GetContests()
        {
            return this._model.GetAllContest().Select(Mapper.Map<Contest,ContestDto>);
        }
        public Contest GetContest(Guid Id)
        {
            return this.context.Contests.Include(c=>c.Submissions).Where(c=>c.Id == Id).FirstOrDefault();
        }

        [HttpDelete]
        public void DeleteContest(Guid Id)
        {
            var contest = this.context.Contests.Include(c => c.Participants).
                Include(c=>c.Standings).
                Include(c=>c.Submissions).
                Where(c => c.Id == Id).FirstOrDefault();
            foreach (var item in contest.Participants)
            {
                item.Contests.Remove(contest);
            }
            foreach (var item in contest.Standings)
            {
                item.Contest = null;
            }
            foreach (var item in contest.Submissions)
            {
                item.Contest = null;
            }
            context.SaveChanges();
            contest = this.unitOfWork.ContestRepository.GetById(Id);
            if (contest == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);
            List<Problem> problems = this.unitOfWork.ProblemRepository.Get().Where(c => c.Contest_Id == Id).ToList();
            foreach (var problem in problems)
            {
                problem.Contest_Id = null;
                this.unitOfWork.ProblemRepository.Update(problem);
                unitOfWork.Save();
            }
            //Contest contest = null;
            
            this.unitOfWork.ContestRepository.Delete(contest);
            this.unitOfWork.Save();
        }
    }
}
