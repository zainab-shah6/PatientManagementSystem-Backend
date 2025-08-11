//namespace PatientManagementSystemAPI.Models
//{
//    public class Diagnosis
//    {
//        public int DiagnosisId { get; set; }
//        public string Description { get; set; } = string.Empty;

//        // Foreign key for Visit
//        public int VisitId { get; set; }

//        // Navigation property
//        public Visit Visit { get; set; } = null!;
//    }
//}

using PatientManagementSystemAPI.Models;

public class Diagnosis
{
    public int DiagnosisId { get; set; }
    public string Description { get; set; } = string.Empty;

    // Foreign key to Visit
    public int VisitId { get; set; }
    public Visit Visit { get; set; } = null!;
}
