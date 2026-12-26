namespace ClinicSystem.Api.DTOs.DoctorDTOs;

public class CreateDoctorDto
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public int YearsOfExperience { get; set; } = default!;
    public string Title { get; set; } = default!;
    public int ClinicId { get; set; }
}