using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientManagementSystemAPI.Data;
using PatientManagementSystemAPI.Models;

namespace PatientManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiagnosisController : ControllerBase
    {
        private readonly PatientManagementSystemDbContext _context;

        public DiagnosisController(PatientManagementSystemDbContext context)
        {
            _context = context;
        }

        // GET: api/Diagnosis/visit/5
        //[HttpGet("visit/{visitId}")]
        //public async Task<ActionResult<IEnumerable<Diagnosis>>> GetDiagnosisByVisit(int visitId)
        //{
        //    var diagnoses = await _context.Diagnoses
        //        .Where(d => d.VisitId == visitId)
        //        .ToListAsync();

        //    return Ok(diagnoses);
        //}

        // POST: api/Diagnosis
        //[HttpPost]
        //public async Task<ActionResult<Diagnosis>> AddDiagnosis(Diagnosis diagnosis)
        //{
        //    _context.Diagnoses.Add(diagnosis);
        //    await _context.SaveChangesAsync();

        //    return CreatedAtAction(nameof(GetDiagnosisByVisit), new { visitId = diagnosis.VisitId }, diagnosis);
        //}
    }
}
