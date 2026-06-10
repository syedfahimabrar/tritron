using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Http;
using AutoMapper;
using DAL;
using Elmah.ContentSyndication;
using Model;
using TritronJudge.DTOS;

namespace TritronJudge.Controllers.API
{
    public class ProblemController : ApiController
    {
        private ITritronUnitOfWork unitOfWork;
        public ProblemController()
        {
            this.unitOfWork = new TritronUnitOfWork(new AppContext());
        }

        public IEnumerable<ProblemDto> GetProblems()
        {
            return this.unitOfWork.ProblemRepository.Get().Select(Mapper.Map<Problem, ProblemDto>);
        }

        //[Route("api/problem/DeleteProblem/{Id}")]
        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public void DeleteProblem(Guid Id)
        {
            var problem = this.unitOfWork.ProblemRepository.GetById(Id);
            if (problem == null)
                throw new HttpResponseException(HttpStatusCode.NotFound);
            var submissions = this.unitOfWork.SubmissionRepository.Get(c => c.Problem.Id == Id).ToList();
            foreach (var item in submissions)
            {
                this.unitOfWork.SubmissionRepository.Delete(item.Id);
                this.unitOfWork.Save();
            }
            this.unitOfWork.ProblemRepository.Delete(problem);
            this.unitOfWork.Save();
        }
    }
}
