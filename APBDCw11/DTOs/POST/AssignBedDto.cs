namespace APBDCw11.DTOs.POST;

public class AssignBedDto
{
    public DateTime From { get; set; }
    public DateTime? To { get; set; } = null;
    public String BedType { get; set; }
    public String Ward { get; set; }
}