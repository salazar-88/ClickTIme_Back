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
    public class meeting_projectsController : ApiController
    {
        private DB_clicktime db = new DB_clicktime();

        // GET: api/meeting_projects
        public IQueryable<meeting_projects> Getmeeting_projects()
        {
            return db.meeting_projects;
        }

        // GET: api/meeting_projects/5
        [ResponseType(typeof(meeting_projects))]
        public IHttpActionResult Getmeeting_projects(int id)
        {
            meeting_projects meeting_projects = db.meeting_projects.Find(id);
            if (meeting_projects == null)
            {
                return NotFound();
            }

            return Ok(meeting_projects);
        }

        // PUT: api/meeting_projects/5
        [ResponseType(typeof(void))]
        public IHttpActionResult Putmeeting_projects(int id, meeting_projects meeting_projects)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != meeting_projects.id)
            {
                return BadRequest();
            }

            db.Entry(meeting_projects).State = EntityState.Modified;

            try
            {
                db.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!meeting_projectsExists(id))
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

        // POST: api/meeting_projects
        [ResponseType(typeof(meeting_projects))]
        public IHttpActionResult Postmeeting_projects(meeting_projects meeting_projects)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            db.meeting_projects.Add(meeting_projects);
            db.SaveChanges();

            return CreatedAtRoute("DefaultApi", new { id = meeting_projects.id }, meeting_projects);
        }

        // DELETE: api/meeting_projects/5
        [ResponseType(typeof(meeting_projects))]
        public IHttpActionResult Deletemeeting_projects(int id)
        {
            meeting_projects meeting_projects = db.meeting_projects.Find(id);
            if (meeting_projects == null)
            {
                return NotFound();
            }

            db.meeting_projects.Remove(meeting_projects);
            db.SaveChanges();

            return Ok(meeting_projects);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool meeting_projectsExists(int id)
        {
            return db.meeting_projects.Count(e => e.id == id) > 0;
        }
    }
}