using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TritronJudge.Controllers
{
    public class SubmitController : Controller
    {
        public SubmitController()
        {
            
        }
        // GET: Submit
        public ActionResult Index()
        {
            return View();
        }

        // GET: Submit/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Submit/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Submit/Create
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

        // GET: Submit/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Submit/Edit/5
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

        // GET: Submit/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Submit/Delete/5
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
