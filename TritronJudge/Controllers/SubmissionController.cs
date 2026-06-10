using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TritronJudge.Controllers
{
    public class SubmissionController : Controller
    {
        // GET: Submission

        // GET: Submission/Details/5
        public ActionResult Details(Guid Id)
        {

            return View();
        }

        public ActionResult SubmissionsFromContest(Guid Id)
        {
            
            return View();
        }

        // GET: Submission/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Submission/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Submission/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Submission/Edit/5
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

        // GET: Submission/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Submission/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
