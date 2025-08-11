//using PatientManagementSystemAPI.Models;

//public class Visit
//{
//    public int VisitId { get; set; }
//    public DateTime VisitDateTime { get; set; }

//    public int PatientId { get; set; }
//    public Patient Patient { get; set; } = null!;

//    public List<Diagnosis> Diagnoses { get; set; } = new();
//    public List<Complaint> Complaints { get; set; } = new();
//}


using PatientManagementSystemAPI.Models;

public class Visit
{
    public int VisitId { get; set; }
    public DateTime VisitDate { get; set; }

    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();
    public ICollection<Diagnosis> Diagnoses { get; set; } = new List<Diagnosis>();
}


