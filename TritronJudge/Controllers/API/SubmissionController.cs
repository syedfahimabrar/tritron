using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Data.Entity;
using AutoMapper;
using DAL;
using Microsoft.AspNet.Identity;
using Model;
using TritronJudge.DTOS;

namespace TritronJudge.Controllers.API
{
    public class SubmissionController : ApiController
    {
        private AppContext context;
        private ITritronUnitOfWork unitOfWork;

        public SubmissionController()
        {
            this.unitOfWork = new TritronUnitOfWork(new AppContext());
            this.context = new AppContext();
        }
        public Submission GetSubmission(Guid Id)
        {
            string username = this.User.Identity.GetUserName();
            bool rolename = this.User.IsInRole("Manager");
            bool inrole = this.User.IsInRole("Admin");
            var submission = this.unitOfWork.SubmissionRepository.Get(c=>c.Id == Id && (c.Participant.Id == username||inrole||c.Contest.Judges.Any(prop=>prop.Id==username)));
            var sub = submission.FirstOrDefault();
            return sub;
        }
    }
}
