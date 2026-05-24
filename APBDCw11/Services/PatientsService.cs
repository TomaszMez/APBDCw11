using APBDCw11.DTOs;
using APBDCw11.DTOs.POST;
using APBDCw11.Exceptions;
using APBDCw11.Models;
using Microsoft.EntityFrameworkCore;

namespace APBDCw11.Services;

public class PatientsService : IPatientsService
{
    private readonly Apbd11Context _context;
    
    public PatientsService(Apbd11Context context)
    {
        _context = context;
    }

    public async Task<List<PatientDetailsDto>> GetAllPatientsAsync(String? search)
    {
        var patients = await _context.Patients.Where(p =>
                p.FirstName.Contains(search == null ? "" : search) || p.LastName.Contains(search == null ? "" : search))
            .Select(pt => new PatientDetailsDto()
            {
                Pesel = pt.Pesel,
                FirstName = pt.FirstName,
                LastName = pt.LastName,
                Age = pt.Age,
                Sex = pt.Sex,
                Admissions = pt.Admissions.Select(ad => new AdmissionDetailsDto()
                {
                    Id = ad.Id,
                    AdmissionDate = ad.AdmissionDate,
                    DischargeDate = ad.DischargeDate,
                    Ward = new WardDetailsDto()
                    {
                        Id = ad.Ward.Id,
                        Name = ad.Ward.Name,
                        Description = ad.Ward.Description,
                    }
                }).ToList(),
                BedAssignments = pt.BedAssignments.Select(ba => new BedAssignmentDetailsDto()
                {
                    Id = ba.Id,
                    From = ba.From,
                    To = ba.To,
                    Bed = new BedDetailsDto()
                    {
                        Id = ba.Bed.Id,
                        BedType = new BedTypeDetailsDto()
                        {
                            Id = ba.Bed.BedType.Id,
                            Name = ba.Bed.BedType.Name,
                            Description = ba.Bed.BedType.Description
                        },
                        Room = new RoomDetailsDto()
                        {
                            Id = ba.Bed.Room.Id,
                            HasTv = ba.Bed.Room.HasTv,
                            Ward = new WardDetailsDto()
                            {
                                Id = ba.Bed.Room.Ward.Id,
                                Name = ba.Bed.Room.Ward.Name,
                                Description = ba.Bed.Room.Ward.Description
                            }
                        }
                    }
                }).ToList()
            }).ToListAsync();
        
        return patients;
    }

    public async Task AssignBedToPeselAsync(AssignBedDto abd, String pesel)
    {
        var requestedTo = abd.To;
        var maxDate = new DateTime(9999, 12, 31, 23, 59, 59, 997);

        if (requestedTo == DateTime.MaxValue || requestedTo > maxDate)
        {
            requestedTo = maxDate;
        }
        
        var bed = await _context.Beds
            .Where(b => b.BedType.Name == abd.BedType)
            .Where(b => b.Room.Ward.Name == abd.Ward)
            .Where(b => !_context.BedAssignments.Any(e =>
                e.BedId == b.Id &&
                e.From < requestedTo  &&
                (e.To == null || e.To > abd.From)))
            .FirstOrDefaultAsync();
        var patient = await _context.Patients.Where(p => p.Pesel.Equals(pesel)).FirstOrDefaultAsync();

        if (bed == null)
        {
            throw new NotFoundException("No available bed found");
        }

        if (patient == null)
        {
            throw new NotFoundException($"No patient with pesel {pesel} found");
        }

        var assignment = new BedAssignment()
        {
            PatientPesel = pesel,
            BedId = bed.Id,
            From = abd.From,
            To = abd.To,
            Bed = bed,
            PatientPeselNavigation = patient
        };
        
        _context.BedAssignments.Add(assignment);
        bed.BedAssignments.Add(assignment);
        patient.BedAssignments.Add(assignment);
        
        await _context.SaveChangesAsync();
    }
}