using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientManagementSystemAPI.Data;
using PatientManagementSystemAPI.Models;

namespace PatientManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientVitalsController : ControllerBase
    {
        private readonly PatientManagementSystemDbContext _context;

        public PatientVitalsController(PatientManagementSystemDbContext context)
        {
            _context = context;
        }

        // GET: api/PatientVitals
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientVitals>>> GetPatientVitals()
        {
            return await _context.PatientVitals.Include(pv => pv.Patient).ToListAsync();
        }

        // GET: api/PatientVitals/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PatientVitals>> GetPatientVitals(int id)
        {
            var patientVitals = await _context.PatientVitals
                .Include(pv => pv.Patient)
                .FirstOrDefaultAsync(pv => pv.PatientVitalsId == id);

            if (patientVitals == null)
            {
                return NotFound();
            }

            return patientVitals;
        }

        // GET: api/PatientVitals/patient/5
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<PatientVitals>>> GetPatientVitalsByPatientId(int patientId)
        {
            var patientVitals = await _context.PatientVitals
                .Where(pv => pv.PatientId == patientId)
                .Include(pv => pv.Patient)
                .ToListAsync();

            return patientVitals;
        }

        // POST: api/PatientVitals
        [HttpPost]
        public async Task<ActionResult<PatientVitals>> PostPatientVitals(PatientVitals patientVitals)
        {
            // Verify that the patient exists
            var patient = await _context.Patients.FindAsync(patientVitals.PatientId);
            if (patient == null)
            {
                return BadRequest("Patient not found");
            }

            _context.PatientVitals.Add(patientVitals);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPatientVitals", new { id = patientVitals.PatientVitalsId }, patientVitals);
        }

        // PUT: api/PatientVitals/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPatientVitals(int id, PatientVitals patientVitals)
        {
            if (id != patientVitals.PatientVitalsId)
            {
                return BadRequest();
            }

            _context.Entry(patientVitals).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PatientVitalsExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/PatientVitals/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePatientVitals(int id)
        {
            var patientVitals = await _context.PatientVitals.FindAsync(id);
            if (patientVitals == null)
            {
                return NotFound();
            }

            _context.PatientVitals.Remove(patientVitals);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PatientVitalsExists(int id)
        {
            return _context.PatientVitals.Any(e => e.PatientVitalsId == id);
        }
    }
}
