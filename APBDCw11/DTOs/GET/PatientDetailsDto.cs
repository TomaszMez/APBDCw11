namespace APBDCw11.DTOs;

public class PatientDetailsDto
{
    public string Pesel { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public int Age { get; set; }

    public bool Sex { get; set; }
    
    public List<AdmissionDetailsDto> Admissions { get; set; }
    
    public List<BedAssignmentDetailsDto> BedAssignments { get; set; }
}