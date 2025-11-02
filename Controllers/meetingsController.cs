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
    public class meetingsController : ApiController
    {
        private DB_clicktime db = new DB_clicktime();

        // GET: api/meetings
        public IQueryable<meeting> Getmeetings()
        {
            return db.meetings;
        }

        // GET: api/meetings/5
        [ResponseType(typeof(meeting))]
        public IHttpActionResult Getmeeting(int id)
        {
            meeting meeting = db.meetings.Find(id);
            if (meeting == null)
            {
                return NotFound();
            }

            return Ok(meeting);
        }

        // PUT: api/meetings/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putmeeting(int id, meeting meeting)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != meeting.id)
            {
                return BadRequest();
            }

            db.Entry(meeting).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!meetingExists(id))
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

        // POST: api/meetings
        [ResponseType(typeof(meeting))]
        public IHttpActionResult Postmeeting(meeting meeting)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.meetings.Add(meeting);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = meeting.id }, meeting);
        }

        // DELETE: api/meetings/5
        [ResponseType(typeof(meeting))]
        public IHttpActionResult Deletemeeting(int id)
        {
            meeting meeting = db.meetings.Find(id);
            if (meeting == null)
            {
                return NotFound();
            }

            db.meetings.Remove(meeting);
            db.SaveChanges();

            return Ok(meeting);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool meetingExists(int id)
        {
            return db.meetings.Count(e => e.id == id) > 0;
        }
    }
}