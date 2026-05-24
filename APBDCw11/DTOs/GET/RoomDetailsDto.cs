namespace APBDCw11.DTOs;

public class RoomDetailsDto
{
    public string Id { get; set; } = null!;

    public bool HasTv { get; set; }
    
    public WardDetailsDto Ward { get; set; }
}