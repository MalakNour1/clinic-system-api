namespace ClinicSystem.Api.DTOs.ClinicDTOs;

public class CreateClinicDto
{
    public string Name { get; set; } = default!;
    public string Speciality { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Location { get; set; } = default!;
}