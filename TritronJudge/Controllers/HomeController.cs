using DAL;
using Model;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using Worker;
namespace TritronJudge.Controllers
{
    public class HomeController : Controller
    {
        private ITritronUnitOfWork unitOfWork;
        public HomeController(ITritronUnitOfWork unitOfWork)
        {

            //var manager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(new ApplicationDbContext()));
            //var admin = new IdentityRole() { Name = "Admin" };
            //var General = new IdentityRole() { Name = "General" };
            //var Moderator = new IdentityRole() { Name = "Moderator" };
            //manager.Create(admin);
            //manager.Create(General);
            //manager.Create(Moderator);
            this.unitOfWork = unitOfWork;
        }
        public ActionResult Index()
        {
            IEnumerable<News> Newses = unitOfWork.NewsRepository.Get().OrderByDescending(c => c.Header).Take(5).ToList();
            return View(Newses);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public ActionResult StartSubmission()
        {
            Program service = new Program();
            service.Start();
            //SubmissionJob job = new SubmissionJob("fahim",null);
            //job.Start();
            return RedirectToAction("Index");


        }
    }
}