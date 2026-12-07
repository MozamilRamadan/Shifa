
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shifa.Application.DTOs.Doctors;
using Shifa.Application.Interfaces.Doctors;

namespace Shifa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [Authorize(Roles = "Patient")]
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? searchTerm,
        [FromQuery] string? specialization,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _doctorService.SearchAsync(
            searchTerm,
            specialization,
            pageNumber,
            pageSize);

        return Ok(result);
    }

    [Authorize(Roles = "Patient,Doctor")]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var profile =
            await _doctorService.GetMyProfileAsync(userId);

        if (profile is null)
            return NotFound();

        return Ok(profile);
    }

    [Authorize(Roles = "Patient")]
    [HttpPost("profile")]
    public async Task<IActionResult> CreateProfile(
        [FromBody] CreateDoctorProfileRequest request)
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var profile =
            await _doctorService.CreateProfileAsync(userId, request);

        return CreatedAtAction(
            nameof(GetMyProfile),
            profile);
    }

    [Authorize(Roles = "Doctor")]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile(
    [FromBody] UpdateDoctorProfileRequest request)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var profile = await _doctorService.UpdateMyProfileAsync(userId, request);

        return Ok(profile);
    }

}
