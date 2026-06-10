using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;

namespace TritronJudge.Controllers.API
{
    public class StandingsController : ApiController
    {
        private AppContext db;
        private readonly TritronUnitOfWork unitofwork;


        public StandingsController()
        {

            db = new AppContext();
            unitofwork = new TritronUnitOfWork(db);

        }

        // GET: api/Standings
        public IQueryable<Standing> GetStandings()
        {
            return db.Standings;
        }

        // GET: api/Standings/5
        public IEnumerable<Standing> Get(Guid Id)
        {
            return unitofwork.StandingRepository.Get(out int total, out int totalDisplay, t => t.Contest.Id == Id, q => q.OrderByDescending(p => p.Participant.Submissions.Count(t => t.CompilerComment == "Accepted" && t.IsContestTime)).
                ThenBy(p => p.score), 1, 10).ToList();
        }

        // PUT: api/Standings/5
        [ResponseType(typeof(void))]
        public async Task<IHttpActionResult> PutStanding(Guid id, Standing standing)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != standing.Id)
            {
                return BadRequest();
            }

            db.Entry(standing).State = EntityState.Modified;

            try
            {
                await db.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!StandingExists(id))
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

        // POST: api/Standings
        [ResponseType(typeof(Standing))]
        //public async Task<IHttpActionResult> PostStanding(Standing standing)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }

        //    db.Standings.Add(standing);

        //    try
        //    {
        //        await db.SaveChangesAsync();
        //    }
        //    catch (DbUpdateException)
        //    {
        //        if (StandingExists(standing.Id))
        //        {
        //            return Conflict();
        //        }
        //        else
        //        {
        //            throw;
        //        }
        //    }

        //    return CreatedAtRoute("DefaultApi", new { id = standing.Id }, standing);
        //}

        // DELETE: api/Standings/5
        [ResponseType(typeof(Standing))]
        //public async Task<IHttpActionResult> DeleteStanding(Guid id)
        //{
        //    Standing standing = await db.Standings.FindAsync(id);
        //    if (standing == null)
        //    {
        //        return NotFound();
        //    }

        //    db.Standings.Remove(standing);
        //    await db.SaveChangesAsync();

        //    return Ok(standing);
        //}

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }

        private bool StandingExists(Guid id)
        {
            return db.Standings.Count(e => e.Id == id) > 0;
        }
    }
}