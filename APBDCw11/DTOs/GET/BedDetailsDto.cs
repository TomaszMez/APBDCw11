namespace APBDCw11.DTOs;

public class BedDetailsDto
{
    public int Id { get; set; }
    
    public BedTypeDetailsDto BedType { get; set; }
    
    public RoomDetailsDto Room { get; set; }
}