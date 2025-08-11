using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientManagementSystemAPI.Data;
using PatientManagementSystemAPI.Models;

namespace PatientManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplaintsController : ControllerBase
    {
        private readonly PatientManagementSystemDbContext _context;

        public ComplaintsController(PatientManagementSystemDbContext context)
        {
            _context = context;
        }

        // GET: api/Complaints/visit/5
        //[HttpGet("visit/{visitId}")]
        //public async Task<ActionResult<IEnumerable<Complaint>>> GetComplaintsByVisit(int visitId)
        //{
        //    var complaints = await _context.Complaints
        //        .Where(c => c.VisitId == visitId)
        //        .ToListAsync();

        //    return Ok(complaints);
        //}

        // POST: api/Complaints
        //[HttpPost]
        //public async Task<ActionResult<Complaint>> AddComplaint(Complaint complaint)
        //{
        //    _context.Complaints.Add(complaint);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction(nameof(GetComplaintsByVisit), new { visitId = complaint.VisitId }, complaint);
        //}
    }
}
