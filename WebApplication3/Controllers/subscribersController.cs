using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using WebApplication3.Models;

namespace WebApplication3.Controllers
{
    public class subscribersController : Controller
    {
        private NRDbContext db = new NRDbContext();

        // GET: subscribers
        public ActionResult Index()
        {
            var subscribers = db.subscribers.Include(s => s.packages);
            return View(subscribers.ToList());
        }

        // GET: subscribers/Details/5
        public ActionResult Details(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            subscriber subscriber = db.subscribers.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            return View(subscriber);
        }

        // GET: subscribers/Create
        public ActionResult Create()
        {
            ViewBag.pack_ID = new SelectList(db.packages, "pack_ID", "pack_name");
            return View();
        }

        // POST: subscribers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "sub_ID,sub_name,sub_email,sub_month,sub_fee,pack_ID")] subscriber subscriber)
        {
            if (ModelState.IsValid)
            {
                subscriber.sub_fee = subscriber.calcsubfee();
                db.subscribers.Add(subscriber);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.pack_ID = new SelectList(db.packages, "pack_ID", "pack_name", subscriber.pack_ID);
            return View(subscriber);
        }

        // GET: subscribers/Edit/5
        public ActionResult Edit(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            subscriber subscriber = db.subscribers.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            ViewBag.pack_ID = new SelectList(db.packages, "pack_ID", "pack_name", subscriber.pack_ID);
            return View(subscriber);
        }

        // POST: subscribers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "sub_ID,sub_name,sub_email,sub_month,sub_fee,pack_ID")] subscriber subscriber)
        {
            if (ModelState.IsValid)
            {
                db.Entry(subscriber).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.pack_ID = new SelectList(db.packages, "pack_ID", "pack_name", subscriber.pack_ID);
            return View(subscriber);
        }

        // GET: subscribers/Delete/5
        public ActionResult Delete(string id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            subscriber subscriber = db.subscribers.Find(id);
            if (subscriber == null)
            {
                return HttpNotFound();
            }
            return View(subscriber);
        }

        // POST: subscribers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            subscriber subscriber = db.subscribers.Find(id);
            db.subscribers.Remove(subscriber);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
