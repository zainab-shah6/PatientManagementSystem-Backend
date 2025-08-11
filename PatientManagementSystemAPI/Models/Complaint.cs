//using PatientManagementSystemAPI.Models;

//public class Complaint
//{
//    public int ComplaintId { get; set; }
//    public string Description { get; set; } = string.Empty;

//    public int VisitId { get; set; }
//    public Visit Visit { get; set; } = null!;
//}


using PatientManagementSystemAPI.Models;

public class Complaint
{
    public int ComplaintId { get; set; }
    public string Description { get; set; } = string.Empty;

    // Foreign key to Visit
    public int VisitId { get; set; }
    public Visit Visit { get; set; } = null!;
}


