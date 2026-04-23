using LabLinkBackend.DTO;
using LabLinkBackend.Models;
using LabLinkBackend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LabLinkBackend.Controller;

[ApiController]
[Route("api/patients")]
[Authorize(Roles = "Receptionist,Admin,Patient")]
public class PatientController : ControllerBase
{
    private readonly IPatientService _service;

    public PatientController(IPatientService service)
    {
        _service = service;
    }

    [HttpPost("upsert")]
    public async Task<IActionResult> Upsert([FromBody] PatientUpsertDto patientUpsertDto)
    {
        if (patientUpsertDto == null)
            return BadRequest(new { message = "Request body cannot be null." });

        if (!patientUpsertDto.IsCreate && (!patientUpsertDto.PatientId.HasValue || patientUpsertDto.PatientId <= 0))
            return BadRequest(new { message = "Valid PatientId is required for update." });

        var result = await _service.UpsertPatientAsync(patientUpsertDto);

        var message = patientUpsertDto.IsCreate
            ? "Patient created successfully."
            : "Patient updated successfully.";

        return Ok(new
        {
            message,
            data = result
        });
    }

    [HttpGet("{patientId}")]
    public async Task<IActionResult> GetById(int patientId)
    {
        if (patientId <= 0)
            return BadRequest(new { message = "patientId must be greater than 0." });

        var result = await _service.GetByIdAsync(patientId);

        if (result == null)
            return NotFound(new { message = "Patient not found." });

        return Ok(new
        {
            message = "Patient retrieved successfully.",
            data = result
        });
    }

    [HttpGet("list")]
    public async Task<IActionResult> Get(
        [FromQuery] string? name,
        [FromQuery] string? phone)
    {
        var result = await _service.GetAsync(name, phone);

        return Ok(new
        {
            message = "Patients retrieved successfully.",
            data = result
        });
    }

    [HttpDelete("{patientId:int:min(1)}")]
    public async Task<IActionResult> Delete(int patientId)
    {
        if (patientId <= 0)
            return BadRequest(new { message = "patientId must be greater than 0." });

        await _service.DeleteAsync(patientId);

        return Ok(new
        {
            message = "Patient deleted successfully."
        });
    }
}