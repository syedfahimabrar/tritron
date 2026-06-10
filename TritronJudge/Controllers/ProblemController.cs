using DAL;
using Microsoft.AspNet.Identity;
using Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TritronJudge.Models;
using Worker;

namespace TritronJudge.Controllers
{
    [Authorize]
    public class ProblemController : Controller
    {
        private IProblemModel _model;
        private readonly IContestModel _contestModel;
        private ITritronUnitOfWork unitOfWork;
        private AppContext _context;
        public ProblemController(IProblemModel model, IContestModel contestModel, ITritronUnitOfWork unitOfWork, AppContext context)
        {
            _model = model;
            _contestModel = contestModel;
            this.unitOfWork = unitOfWork;
            _context = context;
        }

        // GET: Problem
        public ActionResult Index()
        {
            ProblemIndex model = new ProblemIndex();
            string use = User.Identity.GetUserName();
            IQueryable<Judge> judge = _context.Judges.Where(c => c.Id == use);
            if (!judge.Equals(null))
            {
                if (judge.Count() > 0)
                {
                    model.IsJudge = true;
                }
            }
            else
            {
                model.IsJudge = false;
            }

            IQueryable<Problem> problems;
            if (model.IsJudge == false)
            {
                problems = _context.Problems.
                    Include(s => s.Submissions).
                    Where(s => s.Contest.EndTime < DateTime.Now);
            }
            else
            {
                problems = _context.Problems.Include(s => s.Submissions);
            }

            model.Problems = problems;
            //var model = this._model.GetAllProblem();
            return View(model);
        }

        // GET: Problem/Details/5
        public ActionResult Details(Guid Id)
        {
            Problem problem = _context.Problems
                .Include(c => c.Contest)
                .Include(c => c.Contest.Participants)
                .Include(c => c.Submissions)
                .Where(p => p.Id == Id).FirstOrDefault();
            int usercount = 0;
            bool cont = problem.Contest_Id.Equals(null);
            if (!cont)
            {
                usercount = problem.Contest.Participants.Where(c => c.Id == User.Identity.GetUserName()).Count();
                DateTime contestendtime = problem.Contest.EndTime;
                DateTime conteststartime = problem.Contest.StarTime;
                Contest cnts = _context.Contests.Include(c => c.Judges).Where(c => c.Id == problem.Contest_Id).FirstOrDefault();
                ICollection<Judge> judge = cnts.Judges;
                int cnt = 0;
                if (judge.IsNullOrEmpty())
                {
                    cnt = 0;
                }
                else
                {
                    cnt = judge.Where(c => c.Id == User.Identity.GetUserName()).Count();
                }
                if (User.IsInRole("Admin"))
                {
                    cnt = 1;
                }

                if (contestendtime > DateTime.Now && usercount == 0 && cnt == 0)
                {
                    TempData["Message"] = "Sorry, contest is not finished yet.";
                    return HttpNotFound();
                }
                else if (conteststartime > DateTime.Now && usercount == 1 && cnt == 0)
                {
                    TempData["Message"] = "Sorry, contest is not finished yet.";
                    return HttpNotFound();
                }
            }
            string userName = User.Identity.GetUserName();
            ProblemSubmissionModel model = new ProblemSubmissionModel
            {
                Problem = problem,
                Submissions = problem.Submissions
            };
            return View(model);
        }
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Details(ProblemSubmissionModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            byte[] uploadedFile = new byte[model.File.InputStream.Length];
            model.File.InputStream.Read(uploadedFile, 0, uploadedFile.Length);
            Submission submission = new Submission();
            Problem problem = _context.Problems.Include(c => c.Contest).Where(p => p.Id == model.Problem.Id).FirstOrDefault();
            Contest contest = problem.Contest;
            if (contest == null)
            {
                submission.IsContestTime = false;
            }
            else if (DateTime.Now > contest.EndTime)
            {
                submission.IsContestTime = false;
            }
            else
            {
                string use = User.Identity.GetUserName();
                Judge judge = contest.Judges.Where(c => c.Id.Contains(use)).FirstOrDefault();
                if ((judge != null && judge.Id == use) || User.IsInRole("Admin"))
                {
                    submission.IsContestTime = false;
                }
                else
                {
                    submission.IsContestTime = true;
                }
            }
            if (submission.IsContestTime == false)
            {
                int cnt = 0;
                string use = User.Identity.GetUserName();
                IEnumerable<Participant> participants =
                    _context.Participants.Where(c => c.Id == use);
                if (participants != null)
                {
                    cnt = participants.Count();
                    if (cnt > 0)
                    {
                        Participant part = participants.Where(c => c.Id == User.Identity.GetUserName()).FirstOrDefault();
                        submission.Participant = part;
                    }
                    else
                    {
                        Participant part = new Participant
                        {
                            Id = User.Identity.GetUserName()
                        };
                        unitOfWork.ParticipantRepository.Insert(part);
                        unitOfWork.Save();
                        submission.Participant = part;
                    }
                }
                else
                {
                    Participant part = new Participant
                    {
                        Id = User.Identity.GetUserName()
                    };
                    unitOfWork.ParticipantRepository.Insert(part);
                    unitOfWork.Save();
                    submission.Participant = part;
                }
            }
            string user = User.Identity.GetUserName();
            Participant participant = _context.Participants.Where(p => p.Id == user)
                .FirstOrDefault();
            submission.Id = Guid.NewGuid();
            submission.Problem = problem;
            submission.Content = uploadedFile;
            submission.Participant = participant;
            submission.Language = model.Language;
            submission.IsProcessed = false;
            submission.IsCompiledSuccessfully = false;
            submission.SubmissionTime = DateTime.Now;
            if (contest != null)
            {
                contest.Submissions.Add(submission);
            }

            problem.Submissions.Add(submission);
            _context.SaveChanges();
            //problem = this._context.Problems.Include(c => c.Contest).Where(p => p.Id == model.Problem.Id).FirstOrDefault();
            //var contestendtime = problem.Contest.EndTime;
            //if (contestendtime > DateTime.Now)
            //{
            //    TempData["Message"] = "Sorry, contest is not finished yet.";
            //}
            //string userName = this.User.Identity.GetUserName();
            //var submissions = this._context.Submissions.Where(s =>
            //    s.Participant.Id == userName && s.Contest.Id == problem.Contest_Id).ToList();
            //var sodel = new ProblemSubmissionModel();
            //sodel.Problem = problem;
            //sodel.Submissions = submissions;
            return RedirectToAction("Details", new { id = problem.Id });

        }

        // GET: Problem/Create
        public ActionResult Create()
        {
            string use = User.Identity.GetUserName();
            IQueryable<Judge> judge = _context.Judges.Where(c => c.Id == use);
            if (!judge.Equals(null))
            {
                if (judge.Count() > 0)
                {
                    Problem problem = new Problem();
                    DefaultProblemModel model = new DefaultProblemModel();
                    problem.ProblemDescription = model.Problem.ProblemDescription;
                    return View(problem);
                }
            }
            else
            {
                return HttpNotFound();
            }

            return HttpNotFound();
        }

        // POST: Problem/Create
        [HttpPost]
        public ActionResult Create(Problem problem)
        {
            string use = User.Identity.GetUserName();
            IQueryable<Judge> judge = _context.Judges.Where(c => c.Id == use);
            if (!judge.Equals(null))
            {
                if (judge.Count() > 0)
                {
                    User user = unitOfWork.UserRepository.GetById(User.Identity.GetUserId());
                    user.UserSettings = null;
                    problem.ProblemAuthor = user;
                    problem.Id = Guid.NewGuid();
                    unitOfWork.ProblemRepository.Insert(problem);
                    unitOfWork.Save();
                    return RedirectToAction("Index");

                }
            }
            else
            {
                return HttpNotFound();
            }

            return HttpNotFound();

        }
        //get method
        public ActionResult CreateProblemByContest(Guid contestId)
        {
            string use = User.Identity.GetUserName();
            IQueryable<Judge> judge = _context.Judges.Where(c => c.Id == use);
            if (!judge.Equals(null))
            {
                if (judge.Count() > 0)
                {
                    Problem aProblem = new Problem()
                    {
                        Contest_Id = contestId
                    };
                    DefaultProblemModel model = new DefaultProblemModel();
                    aProblem.ProblemDescription = model.Problem.ProblemDescription;
                    return View(aProblem);

                }
            }
            else
            {
                return HttpNotFound();
            }
            //Contest aContest = new Contest() {Id = contestId};
            return HttpNotFound();
        }
        //post method
        [HttpPost]
        public ActionResult CreateProblemByContest(Problem problem)
        {
            string use = User.Identity.GetUserName();
            IQueryable<Judge> judge = _context.Judges.Where(c => c.Id == use);
            if (!judge.Equals(null))
            {
                if (judge.Count() > 0)
                {
                    problem.Id = Guid.NewGuid();
                    User user = unitOfWork.UserRepository.GetById(User.Identity.GetUserId());
                    user.UserSettings = null;
                    problem.ProblemAuthor = user;
                    Contest contest = unitOfWork.ContestRepository.GetById(problem.Contest_Id);
                    problem.Contest = contest;
                    unitOfWork.ProblemRepository.Insert(problem);
                    contest.Problems.Add(problem);
                    unitOfWork.ContestRepository.Update(contest);
                    unitOfWork.Save();
                    return RedirectToAction("Index");
                }
                return HttpNotFound();
            }
            else
            {
                return HttpNotFound();
            }
            //try
            //{

            //}
            //catch
            //{
            //    return View();
            //}
        }


        // GET: Problem/Edit/5
        public ActionResult Edit(Guid Id)
        {
            ProblemCreateModel model = new ProblemCreateModel();
            Problem problem = _context.Problems.Include(c => c.ProblemAuthor).Where(c => c.Id == Id).FirstOrDefault();
            User user = unitOfWork.UserRepository.GetById(User.Identity.GetUserId());
            if (problem.ProblemAuthor.Email != user.Email && user.UserName != "lazyfahim")
            {
                return HttpNotFound();
            }

            model.Problem = problem;
            return View(model);
        }

        // POST: Problem/Edit/5
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Edit(ProblemCreateModel model)
        {
            //try
            //{
            // TODO: Add update logic here
            Problem problem = model.Problem;
            Problem preproblem = _context.Problems.Include(c => c.ProblemAuthor).Where(c => c.Id == problem.Id).FirstOrDefault();
            if (model.Input == null)
            {
                problem.InputData = preproblem.InputData;
            }
            else
            {
                byte[] inputedFile = new byte[model.Input.InputStream.Length];
                model.Input.InputStream.Read(inputedFile, 0, inputedFile.Length);
                string input = System.Text.Encoding.UTF8.GetString(inputedFile);
                problem.InputData = inputedFile;
            }
            if (model.Output == null)
            {
                problem.OutputData = preproblem.OutputData;
            }
            else
            {
                byte[] outputedFile = new byte[model.Output.InputStream.Length];
                model.Output.InputStream.Read(outputedFile, 0, outputedFile.Length);

                string output = System.Text.Encoding.UTF8.GetString(outputedFile);

                problem.OutputData = outputedFile;
            }

            unitOfWork.ProblemRepository.Update(problem);
            unitOfWork.Save();
            return RedirectToAction("Index");
            //}
            //catch
            //{
            //    return View();
            //}
        }

        // GET: Problem/Delete/5
        [Authorize(Roles = "Admin")]
        public ActionResult Delete(Guid id)
        {
            Problem mod = _model.GetProblem(id);
            return View(mod);
        }

        // POST: Problem/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult Delete(Problem problem)
        {
            _model.DeleteProblem(problem);

            return RedirectToAction("Index");

        }
    }
}
