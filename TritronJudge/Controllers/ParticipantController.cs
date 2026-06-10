using DAL;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using TritronJudge.Models;

namespace TritronJudge.Controllers
{

    public class ParticipantController : Controller
    {
        private ApplicationUserManager _userManager;
        private readonly AppContext context;
        private ITritronUnitOfWork unitOfWork;
        public ParticipantController(AppContext context, ITritronUnitOfWork unitOfWork)
        {
            this.context = context;
            this.unitOfWork = unitOfWork;
        }
        public ParticipantController(ApplicationUserManager userManager)
        {
            UserManager = userManager;
        }
        public ApplicationUserManager UserManager
        {
            get => _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            private set => _userManager = value;
        }
        // GET: Participant
        public ActionResult Index()
        {
            string particpantName = User.Identity.GetUserName();
            Participant ext = unitOfWork.ParticipantRepository.GetById(particpantName);
            return View();
        }
        public ActionResult RegistrationForContest(Guid Id)
        {
            string particpantName = User.Identity.GetUserName();
            Participant participant = unitOfWork.ParticipantRepository.GetById(particpantName);
            if (participant == null)
            {
                participant = new Participant() { Id = particpantName };
                unitOfWork.ParticipantRepository.Insert(participant);
                unitOfWork.Save();
            }
            Contest contest = unitOfWork.ContestRepository.GetById(Id);
            if (contest.StarTime < DateTime.Now)
            {
                return Content("Registration time is over");
            }
            //contest.Participants.Add(participant);
            //this.unitOfWork.ContestRepository.Update(contest);
            unitOfWork.ParticipantRepository.Update(participant);
            unitOfWork.Save();
            participant.Contests.Add(contest);
            Standing standing = new Standing
            {
                Id = Guid.NewGuid(),
                Contest = contest,
                Participant = participant
            };
            unitOfWork.StandingRepository.Insert(standing);
            unitOfWork.Save();
            return Redirect(ControllerContext.HttpContext.Request.UrlReferrer.ToString());
        }

        [Authorize(Roles = "Admin")]
        public ActionResult CsvReg(Guid Id)
        {
            CsvModel model = new CsvModel
            {
                ContestId = Id
            };
            return View(model);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateInput(false)]
        public async Task<ActionResult> CsvReg(Guid Id, HttpPostedFileBase file)
        {
            MemoryStream pdfStream;
            using (StreamReader reader = new StreamReader(file.InputStream))
            {
                List<string> listA = new List<string>();
                List<string> listB = new List<string>();
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("{0},{1}", "UserName", "PassWord") + Environment.NewLine);
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    string[] values = line.Split(',');

                    try
                    {
                        RegisterViewModel model = new RegisterViewModel()
                        {
                            UserName = values[1],
                            Email = values[1] + "@tritronjudge.com",
                            Password = Membership.GeneratePassword(8, 0)
                        };
                        ApplicationUser user = new ApplicationUser { UserName = model.UserName, Email = model.Email, EmailConfirmed = true };
                        IdentityResult result = await UserManager.CreateAsync(user, model.Password);
                        if (result.Succeeded)
                        {
                            await UserManager.AddToRoleAsync(user.Id, "General");
                            sb.Append(string.Format("{0},{1}", model.UserName, model.Password) + Environment.NewLine);
                        }
                        string particpantName = values[1];
                        Participant participant = unitOfWork.ParticipantRepository.GetById(particpantName);
                        if (participant == null)
                        {
                            participant = new Participant() { Id = particpantName };
                            unitOfWork.ParticipantRepository.Insert(participant);
                            unitOfWork.Save();
                        }
                        Contest contest = unitOfWork.ContestRepository.GetById(Id);
                        //contest.Participants.Add(participant);
                        //this.unitOfWork.ContestRepository.Update(contest);
                        unitOfWork.ParticipantRepository.Update(participant);
                        unitOfWork.Save();
                        participant.Contests.Add(contest);
                        Standing standing = new Standing
                        {
                            Id = Guid.NewGuid(),
                            Contest = contest,
                            Participant = participant
                        };
                        unitOfWork.StandingRepository.Insert(standing);
                        unitOfWork.Save();
                    }
                    catch (Exception)
                    {

                        throw;
                    }

                    listA.Add(values[1]);
                    //listB.Add(values[1]);
                }
                byte[] byteArray = Encoding.ASCII.GetBytes(sb.ToString());
                pdfStream = new MemoryStream();
                pdfStream.Write(byteArray, 0, byteArray.Length);
                pdfStream.Position = 0;
                //return new FileStreamResult(pdfStream, "application/pdf");
            }
            return new FileStreamResult(pdfStream, "application/csv");
            //return Redirect(ControllerContext.HttpContext.Request.UrlReferrer.ToString());
        }
    }
}