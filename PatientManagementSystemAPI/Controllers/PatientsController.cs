using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PatientManagementSystemAPI.Data;
using PatientManagementSystemAPI.Models;
using System;
using System.Threading.Tasks;
using System.Linq;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly PatientManagementSystemDbContext _context;

    public PatientsController(PatientManagementSystemDbContext context)
    {
        _context = context;
    }

    // Get all patients
    [HttpGet]
    public async Task<IActionResult> GetAllPatients()
    {
        try
        {
            var patients = await _context.Patients.ToListAsync();
            return Ok(patients);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving patients", error = ex.Message });
        }
    }

    //  - Get patient by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetPatientById(int id)
    {
        try
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
                return NotFound(new { message = "Patient not found" });

            return Ok(patient);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error retrieving patient", error = ex.Message });
        }
    }

    // POST: api/Patients - Add new patient
    [HttpPost("addpatient")]
    public async Task<ActionResult<object>> AddPatient([FromBody] Patient patient)
    {
        try
        {
            Console.WriteLine("=== BACKEND ADD PATIENT DEBUG ===");
            Console.WriteLine($"1. Request Content-Type: {HttpContext.Request.ContentType}");
            Console.WriteLine($"2. Request Method: {HttpContext.Request.Method}");
            Console.WriteLine($"3. Request Path: {HttpContext.Request.Path}");
            Console.WriteLine($"4. Request Headers:");

            foreach (var header in HttpContext.Request.Headers)
            {
                Console.WriteLine($"   {header.Key}: {header.Value}");
            }

            // Read the raw request body
            HttpContext.Request.EnableBuffering();
            HttpContext.Request.Body.Position = 0;
            using var reader = new StreamReader(HttpContext.Request.Body);
            var requestBody = await reader.ReadToEndAsync();
            HttpContext.Request.Body.Position = 0;

            Console.WriteLine($"5. Raw request body: '{requestBody}'");
            Console.WriteLine($"6. Raw request body length: {requestBody?.Length ?? 0}");

            if (patient == null)
            {
                Console.WriteLine("7. ERROR - Patient object is NULL after model binding");
                return BadRequest(new
                {
                    message = "Patient data is required.",
                    rawBody = requestBody,
                    debug = "Patient object was null after model binding"
                });
            }

            Console.WriteLine("8. Patient object after model binding:");
            Console.WriteLine($"   PatientId: {patient.PatientId}");
            Console.WriteLine($"   Name: '{patient.Name}' (length: {patient.Name?.Length ?? 0})");
            Console.WriteLine($"   PhoneNumber: '{patient.PhoneNumber}' (length: {patient.PhoneNumber?.Length ?? 0})");
            Console.WriteLine($"   Address: '{patient.Address}' (length: {patient.Address?.Length ?? 0})");
            Console.WriteLine($"   DoctorName: '{patient.DoctorName}' (length: {patient.DoctorName?.Length ?? 0})");

            // Check for null vs empty vs whitespace
            Console.WriteLine("9. Detailed field analysis:");
            Console.WriteLine($"   Name - IsNull: {patient.Name == null}, IsEmpty: {string.IsNullOrEmpty(patient.Name)}, IsWhitespace: {string.IsNullOrWhiteSpace(patient.Name)}");
            Console.WriteLine($"   PhoneNumber - IsNull: {patient.PhoneNumber == null}, IsEmpty: {string.IsNullOrEmpty(patient.PhoneNumber)}, IsWhitespace: {string.IsNullOrWhiteSpace(patient.PhoneNumber)}");
            Console.WriteLine($"   Address - IsNull: {patient.Address == null}, IsEmpty: {string.IsNullOrEmpty(patient.Address)}, IsWhitespace: {string.IsNullOrWhiteSpace(patient.Address)}");
            Console.WriteLine($"   DoctorName - IsNull: {patient.DoctorName == null}, IsEmpty: {string.IsNullOrEmpty(patient.DoctorName)}, IsWhitespace: {string.IsNullOrWhiteSpace(patient.DoctorName)}");

            var missingFields = new List<string>();

            if (string.IsNullOrWhiteSpace(patient.Name))
                missingFields.Add("Name");
            if (string.IsNullOrWhiteSpace(patient.PhoneNumber))
                missingFields.Add("PhoneNumber");
            if (string.IsNullOrWhiteSpace(patient.Address))
                missingFields.Add("Address");
            if (string.IsNullOrWhiteSpace(patient.DoctorName))
                missingFields.Add("DoctorName");

            if (missingFields.Any())
            {
                var errorMessage = $"The following fields are required but missing or empty: {string.Join(", ", missingFields)}";
                Console.WriteLine($"10. VALIDATION FAILED: {errorMessage}");
                return BadRequest(new
                {
                    message = errorMessage,
                    missingFields = missingFields,
                    receivedData = new
                    {
                        Name = patient.Name ?? "null",
                        PhoneNumber = patient.PhoneNumber ?? "null",
                        Address = patient.Address ?? "null",
                        DoctorName = patient.DoctorName ?? "null"
                    },
                    rawBody = requestBody
                });
            }

            Console.WriteLine("11. Validation passed, adding to database...");

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            Console.WriteLine("12. SUCCESS - Patient added to database");
            Console.WriteLine("=== END BACKEND DEBUG ===");

            return Ok(new
            {
                message = "Patient added successfully.",
                success = true,
                patient = patient
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"EXCEPTION in AddPatient: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            Console.WriteLine("=== END BACKEND DEBUG (EXCEPTION) ===");
            return StatusCode(500, new { message = "Error adding patient", error = ex.Message });
        }
    }

    //// POST: api/Patients - Update patient
    //[HttpPost("update/{id}")]
    //public async Task<IActionResult> UpdatePatient(int id, [FromBody] Patient updatedPatient)
    //{
    //    try
    //    {
    //        var patient = await _context.Patients.FindAsync(id);
    //        if (patient == null)
    //            return NotFound(new { message = "Patient not found" });

    //        patient.Name = updatedPatient.Name;
    //        patient.PhoneNumber = updatedPatient.PhoneNumber;
    //        patient.Address = updatedPatient.Address;
    //        patient.DoctorName = updatedPatient.DoctorName;

    //        _context.Patients.Update(patient);
    //        await _context.SaveChangesAsync();

    //        return Ok(new { message = "Patient updated successfully.", success = true, patient = patient });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, new { message = "Error updating patient", error = ex.Message });
    //    }
    //}

    // POST: api/Patients - Delete patient
    [HttpPost("delete/{id}")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        try
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
                return NotFound(new { message = "Patient not found" });

            _context.Patients.Remove(patient);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Patient deleted successfully.", success = true });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error deleting patient", error = ex.Message });
        }
    }

    // GET: api/Patients/search
    [HttpGet("search")]
    public async Task<IActionResult> SearchPatients([FromQuery] string query) 
    {
        try
        {
            if (string.IsNullOrWhiteSpace(query))
                return BadRequest(new { message = "Search query is required" });

            var patients = await _context.Patients
                .Where(p => p.Name.Contains(query) ||
                           p.PatientId.ToString().Contains(query))
                .ToListAsync();

            return Ok(patients);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "Error searching patients", error = ex.Message });
        }
    }
}


