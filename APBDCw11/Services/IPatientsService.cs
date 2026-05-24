using APBDCw11.DTOs;
using APBDCw11.DTOs.POST;
using APBDCw11.Models;

namespace APBDCw11.Services;

public interface IPatientsService
{
    public Task<List<PatientDetailsDto>> GetAllPatientsAsync(String? search);
    public Task AssignBedToPeselAsync(AssignBedDto abd, String pesel);
}