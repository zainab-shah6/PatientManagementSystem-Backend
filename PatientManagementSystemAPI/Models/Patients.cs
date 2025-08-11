using Microsoft.Identity.Client;
namespace PatientManagementSystemAPI.Models
{
    public class Patient
    {
        public int PatientId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string DoctorName { get; set; } = string.Empty;

        public ICollection<PatientVitals> PatientVital { get; set; }   
    }
}