namespace APBDCw11.DTOs;

public class BedAssignmentDetailsDto
{
    public int Id { get; set; }

    public DateTime From { get; set; }

    public DateTime? To { get; set; }
    
    public BedDetailsDto Bed { get; set; }
}