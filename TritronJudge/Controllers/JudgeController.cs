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
    [Authorize(Roles = "Admin")]
    public class JudgeController : Controller
    {
        private IJudgeModel _model;
        private ITritronUnitOfWork _unitOfWork;
        public JudgeController(IJudgeModel model,ITritronUnitOfWork unitOfWork)
        {
            this._model = model;
            this._unitOfWork = unitOfWork;
        }
        // GET: Judge
        public ActionResult Index()
        {
            var mod  = this._model.GetJudges();
            return View(mod);
        }

        // GET: Judge/Details/5
        public ActionResult Details(string UserName)
        {
            var mod = this._unitOfWork.JudgeRepository.GetById(UserName);
            var contests = mod.Contests.ToList();
            return View(mod);
        }

        // GET: Judge/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Judge/Create
        [HttpPost]
        public ActionResult Create(Judge judge)
        {
            try
            {
                this._model.CreateJudge(judge);

                return RedirectToAction("Index");
            }
            catch(Exception ex)
            {
                return Content(ex.ToString());
            }
        }

        // GET: Judge/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Judge/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Judge/Delete/5
        public ActionResult Delete(string UserName)
        {
            var model = this._unitOfWork.JudgeRepository.GetById(UserName);
            return View(model);
        }

        // POST: Judge/Delete/5
        [HttpPost]
        public ActionResult Delete(Judge judge)
        {
            try
            {
                // TODO: Add delete logic here
                this._unitOfWork.JudgeRepository.Delete(judge);
                this._unitOfWork.Save();


                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
