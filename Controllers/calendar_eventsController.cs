using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Description;
using ClickTIme_Back.Models;

namespace ClickTIme_Back.Controllers
{
    public class calendar_eventsController : ApiController
    {
        private DB_clicktime db = new DB_clicktime();

        // GET: api/calendar_events
        public IQueryable<calendar_events> Getcalendar_events()
        {
            return db.calendar_events;
        }

        // GET: api/calendar_events/5
        [ResponseType(typeof(calendar_events))]
        public IHttpActionResult Getcalendar_events(int id)
        {
            calendar_events calendar_events = db.calendar_events.Find(id);
            if (calendar_events == null)
            {
                return NotFound();
            }

            return Ok(calendar_events);
        }

        // PUT: api/calendar_events/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putcalendar_events(int id, calendar_events calendar_events)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != calendar_events.id)
            {
                return BadRequest();
            }

            db.Entry(calendar_events).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!calendar_eventsExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return StatusCode(HttpStatusCode.NoContent);
        }

        // POST: api/calendar_events
        [ResponseType(typeof(calendar_events))]
        public IHttpActionResult Postcalendar_events(calendar_events calendar_events)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.calendar_events.Add(calendar_events);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = calendar_events.id }, calendar_events);
        }

        // DELETE: api/calendar_events/5
        [ResponseType(typeof(calendar_events))]
        public IHttpActionResult Deletecalendar_events(int id)
        {
            calendar_events calendar_events = db.calendar_events.Find(id);
            if (calendar_events == null)
            {
                return NotFound();
            }

            db.calendar_events.Remove(calendar_events);
            db.SaveChanges();

            return Ok(calendar_events);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool calendar_eventsExists(int id)
        {
            return db.calendar_events.Count(e => e.id == id) > 0;
        }
    }
}