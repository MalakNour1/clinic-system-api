using ClinicSystem.Api.Models.Enums;

namespace ClinicSystem.Api.Models;

public class Doctor : BaseEntity
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public int YearsOfExperience { get; set; } = default!;
    public Title Title { get; set; }
    public int ClinicId { get; set; }
    public Clinic Clinic { get; set; } = default!;
}