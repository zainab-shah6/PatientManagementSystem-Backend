//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using PatientManagementSystemAPI.Data;
//using PatientManagementSystemAPI.Models;

//namespace PatientManagementSystemAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class VisitsController : ControllerBase
//    {
//        private readonly PatientManagementSystemDbContext _context;

//        public VisitsController(PatientManagementSystemDbContext context)
//        {
//            _context = context;
//        }

//        // Get all visits of a specific patient
//        [HttpGet("patient/{patientId}")]
//        public async Task<ActionResult<IEnumerable<Visit>>> GetVisitsByPatient(int patientId)
//        {
//            var visits = await _context.Visits
//                .Where(v => v.PatientId == patientId)  // Fixed here
//                .Include(v => v.Diagnoses) // Include Diagnoses if you want them in result
//                .ToListAsync();

//            if (visits == null || visits.Count == 0)
//                return NotFound("No visits found for this patient.");

//            return Ok(visits);
//        }

//        // Add a new visit
//        [HttpPost]
//        public async Task<ActionResult<Visit>> AddVisit(Visit visit)
//        {
//            var patientExists = await _context.Patients.AnyAsync(p => p.PatientId == visit.PatientId);
//            if (!patientExists)
//                return BadRequest("Invalid Patient ID.");

//            _context.Visits.Add(visit);
//            await _context.SaveChangesAsync();

//            return CreatedAtAction(nameof(GetVisitsByPatient), new { patientId = visit.PatientId }, visit);
//        }
//    }
//}
