namespace PatientManagementSystemAPI.Models
{
    public class PatientVitals
    {
        public int PatientVitalsId { get; set; } 
        public string BloodPressure { get; set; } = string.Empty;
        public string Temperature { get; set; } = string.Empty;
        public string OxygenSaturation { get; set; } = string.Empty;
        public string HeartRate { get; set; } = string.Empty;

        // Foreign key
        public int PatientId { get; set; }
        public Patient Patient { get; set; }    
    }
}
