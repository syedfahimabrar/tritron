using DAL;
using DAL.NotifierEntities;
using Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using TritronJudge.Models;

namespace TritronJudge.Controllers
{
    public class ContestController : Controller
    {
        private IContestModel _model;
        private IProblemModel _problemModel;
        private ITritronUnitOfWork _unitOfWork;
        private AppContext _context;

        //api added
        public ContestController(IContestModel model, IProblemModel _problemModel, ITritronUnitOfWork unitOfWork, AppContext context)
        {
            _model = model;
            this._problemModel = _problemModel;
            _unitOfWork = unitOfWork;
            _context = context;
        }
        // GET: Contest
        public ActionResult Index()
        {
            Console.WriteLine(User.Identity.Name);
            IEnumerable<Contest> model = _model.GetAllContest();
            return View(model);
        }

        // GET: Contest/Details/5
        public ActionResult Details(Guid Id)
        {
            //Contest con = _unitOfWork.ContestRepository.Get()
            Contest model = _context.Contests.
                Include(x => x.Judges).
                Include(y => y.Problems).
                Include(z => z.Participants).
                Where(i => i.Id == Id).FirstOrDefault();
            List<Submission> submissions = _context.Submissions.Include(c => c.Participant).Where(c => c.Contest.Id == Id && !c.Participant.Equals(null)).ToList();
            model.Submissions = submissions;
            //DbSet<Standing> collection = _context.GetObjectQuery(Standings);
            //IEnumerable<>

            IQueryable<Standing> collection = _context.Standings.AsQueryable();
            ViewBag.NotifierEntity = DbContextExtensions.GetNotifierEntity<Standing>(_context, collection).ToJson();
            return View(model);
        }

        public ActionResult StandingPartial(Guid Id)
        {
            Contest model = _context.Contests.
                Include(x => x.Standings).
                Where(i => i.Id == Id).FirstOrDefault();
            //DbSet<Standing> collection = _context.GetObjectQuery(Standings);
            //IEnumerable<>

            IQueryable<Standing> collection = _context.Standings.AsQueryable();
            ViewBag.NotifierEntity = DbContextExtensions.GetNotifierEntity<Standing>(_context, collection).ToJson();
            return PartialView(model);
        }

        [Authorize(Roles = "Admin")]// GET: Contest/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Contest/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult Create(Contest contest)
        {
            try
            {
                _model.CreateContest(contest);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Contest/Edit/5
        public ActionResult Edit(Guid id)
        {
            Judge juge = new Judge();
            juge = _context.Judges.Include(x => x.Contests).Where(i => i.Id == User.Identity.Name)
                .FirstOrDefault();
            Contest model = _context.Contests.Include(x => x.Judges).Include(y => y.Problems).Where(i => i.Id == id).FirstOrDefault();

            if (model == null)
            {
                TempData["Message"] = "Page not found";
                return RedirectToAction("Login", "Account");
            }
            bool enableEdit = model.Judges.Contains(juge);
            if (enableEdit || User.IsInRole("Admin"))
            {
                return View(model);
            }
            TempData["Message"] = "Sorry, you are unauthorized to do this operation";
            return RedirectToAction("Login", "Account");
        }

        // POST: Contest/Edit/5

        [HttpPost]
        public ActionResult Edit(Contest contest)
        {
            try
            {

                _model.EditContest(contest);

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
        [Authorize(Roles = "Admin")]
        public ActionResult AddJudge(Guid id)
        {
            JudgeContestModel model = new JudgeContestModel();
            Contest contest = _unitOfWork.ContestRepository.GetById(id);
            model.Contest = contest;
            return View(model);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public ActionResult AddJudge(JudgeContestModel model)
        {
            Contest contest = _unitOfWork.ContestRepository.GetById(model.Contest.Id);
            Judge judge = _unitOfWork.JudgeRepository.GetById(model.Judge.Id);
            contest.Judges.Add(judge);
            judge.Contests.Add(contest);
            _unitOfWork.JudgeRepository.Update(judge);
            _unitOfWork.ContestRepository.Update(contest);
            _unitOfWork.Save();
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Admin")]
        // GET: Contest/Delete/5
        public ActionResult Delete(Guid id)
        {
            Contest model = _unitOfWork.ContestRepository.GetById(id);
            return View(model);
        }
        [Authorize(Roles = "Admin")]
        // POST: Contest/Delete/5
        [HttpPost]
        public ActionResult Delete(Contest contest)
        {
            try
            {
                List<Problem> problems = _problemModel.GetAllProblem().Where(C => C.Contest_Id == contest.Id).ToList();
                foreach (Problem problem in problems)
                {
                    problem.Contest_Id = null;
                    _problemModel.UpDateProblem(problem);
                }
                _model.DeleteContest(contest);

                return RedirectToAction("Index");
            }
            catch
            {

                return View();
            }
        }
    }
}

