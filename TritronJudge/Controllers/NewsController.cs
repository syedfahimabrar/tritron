using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DAL;
using Model;
using TritronJudge.Models;

namespace TritronJudge.Controllers
{
    public class NewsController : Controller
    {
        private ITritronUnitOfWork unitOfWork;

        public NewsController(ITritronUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        // GET: News
        public ActionResult Index()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        public ActionResult Create()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateInput(false)]
        public ActionResult Create(NewsCreateModel model)
        {
            News news = model.News;
            byte[] inputedFile = new byte[model.Image.InputStream.Length];
            model.Image.InputStream.Read(inputedFile, 0, inputedFile.Length);
            news.Image = inputedFile;
            news.Id = Guid.NewGuid();
            this.unitOfWork.NewsRepository.Insert(news);
            this.unitOfWork.Save();
            return View();
        }
        public ActionResult Details(Guid Id)
        {
            var model =  this.unitOfWork.NewsRepository.GetById(Id);
            return View(model);
        }
        [Authorize(Roles = "Admin")]
        public ActionResult Edit(Guid Id)
        {
            var news = this.unitOfWork.NewsRepository.GetById(Id);
            var model = new NewsCreateModel();
            model.News = news;
            return View(model);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateInput(false)]
        public ActionResult Edit(NewsCreateModel model)
        {
            News news = model.News;
            byte[] inputedFile = new byte[model.Image.InputStream.Length];
            model.Image.InputStream.Read(inputedFile, 0, inputedFile.Length);
            news.Image = inputedFile;
            this.unitOfWork.NewsRepository.Update(news);
            this.unitOfWork.Save();
            return View();
        }
        [Authorize(Roles = "Admin")]
        public ActionResult Delete(Guid Id)
        {
            this.unitOfWork.NewsRepository.Delete(Id);
            this.unitOfWork.Save();
            return RedirectToAction("Index","Home");
        }
    }
}