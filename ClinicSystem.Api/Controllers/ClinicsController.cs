using ClinicSystem.Api.DTOs.ClinicDTOs;
using ClinicSystem.Api.Services.Contract;
using Microsoft.AspNetCore.Mvc;
namespace ClinicSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
public class ClinicsController : ControllerBase
{
    private readonly IClinicService _clinicService;

    public ClinicsController(IClinicService clinicService)
    {
        _clinicService = clinicService;
    }

    [HttpGet]
    // GET BaseUrl/api/clinics
    // 200 & 500
    [ProducesResponseType(typeof(IEnumerable<ClinicDto>), StatusCodes.Status200OK)] // We can delete typeof(IEnumerable<ClinicDto>) as we return ActionResult<IEnumerable<ClinicDto>> (default for swagger)
    public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
    {
        var clinics = await _clinicService.GetAllClinicsAsync(ct);
        return Ok(clinics);
    }

    [HttpGet("{id:int}")] //Template
    // 200 & 500 & 400
    [ProducesResponseType(StatusCodes.Status200OK)] // with shaping
    [ProducesResponseType(StatusCodes.Status404NotFound)] // 404 Error automatically does typeof(ProblemDetails)
    public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
    {
        var clinic = await _clinicService.GetClinicByIdAsync(id, ct);
        return clinic is null ? NotFound() : Ok(clinic);
    }

    [HttpPost]
    // 201 & 400 & 500 & 409
    [ProducesResponseType(typeof(ClinicDto), StatusCodes.Status201Created)] // 201 with shaping for data we need to tell him as it is not expected for swagger.
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto dto, CancellationToken ct)
    {
        var clinic = await _clinicService.CreateClinicAsync(dto, ct); // Response Body
        return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        //ActionName: action required to retrieve created resource
        // +
        //RouteValues: values required to retrieve created resource
        // = Location : /api/clinics/id In response headers
        //Value: created resource that will be in the body of the response 
    }

    [HttpPut("{id:int}")]
    // 204 & 400 & 500 & 404 
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, UpdateClinicDto dto, CancellationToken ct) 
        => await _clinicService.UpdateClinicAsync(id , dto , ct) ? NoContent() : NotFound();
    

    [HttpPatch("{id:int}/status")]
    // 204 & 400 & 500 & 404 
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangeStatus(int id, UpdateClinicStatusDto dto, CancellationToken ct) 
        => await _clinicService.ChangeClinicStatusAsync(id , dto, ct) ? NoContent() : NotFound();

    [HttpDelete("{id:int}")]
    // 204 & 500 & 404 
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) 
        => await  _clinicService.DeleteClinicAsync(id, ct) ? NoContent() : NotFound();
}