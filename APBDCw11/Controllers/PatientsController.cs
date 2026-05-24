using APBDCw11.DTOs.POST;
using APBDCw11.Exceptions;
using APBDCw11.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBDCw11.Controllers;

[ApiController]
public class PatientsController : Controller
{
    private readonly IPatientsService _patientsService;

    public PatientsController(IPatientsService patientsService)
    {
        _patientsService = patientsService;
    }

    [HttpGet]
    [Route("/api/patients")]
    public async Task<IActionResult> GetPatients([FromQuery] string? search = null)
    {
        try
        {
            var result = await _patientsService.GetAllPatientsAsync(search);
            return Ok(result);
        }
        catch (Exception e)
        {
            return StatusCode(500, "Internal Server Error: " + e.Message);
        }
    }

    [HttpPost]
    [Route("/api/patients/{pesel}/bedassignments")]
    public async Task<IActionResult> AssignBed([FromBody] AssignBedDto dto, String pesel)
    {
        try
        {
            await _patientsService.AssignBedToPeselAsync(dto, pesel);
            return Ok();
        }
        catch (NotFoundException nfe)
        {
            return NotFound(nfe.Message);
        }
        catch (Exception e)
        {
            return StatusCode(500, "Internal Server Error: " + e.Message);
        }
    }
}