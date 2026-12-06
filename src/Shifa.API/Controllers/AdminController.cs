using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shifa.Application.DTOs.Admin;
using Shifa.Application.Interfaces.Admin;

namespace Shifa.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var result = await _adminService.GetDashboardAsync();
        return Ok(result);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _adminService.GetUsersAsync(
            pageNumber, pageSize);

        return Ok(result);
    }

    [HttpGet("patients")]
    public async Task<IActionResult> GetPatients(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _adminService.GetPatientsAsync(
            pageNumber, pageSize);

        return Ok(result);
    }

    [HttpGet("permissions")]
    public async Task<IActionResult> GetPermissions(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        var result = await _adminService.GetPermissionsAsync(
            pageNumber,
            pageSize);

        return Ok(result);
    }

    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? action = null,
        [FromQuery] string? entityName = null,
        [FromQuery] int? userId = null)
    {
        var result = await _adminService.GetAuditLogsAsync(
            pageNumber,
            pageSize,
            action,
            entityName,
            userId);

        return Ok(result);
    }

    [HttpGet("doctors")]
    public async Task<IActionResult> GetDoctors(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        var result = await _adminService.GetDoctorsAsync(
            pageNumber, pageSize);

        return Ok(result);
    }

    [HttpGet("medical-records")]
    public async Task<IActionResult> GetMedicalRecords(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        var result = await _adminService.GetMedicalRecordsAsync(
            pageNumber,
            pageSize);

        return Ok(result);
    }

    [HttpGet("appointments")]
    public async Task<IActionResult> GetAppointments(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
    {
        var result = await _adminService.GetAppointmentsAsync(
            pageNumber,
            pageSize);

        return Ok(result);
    }

    [HttpPut("users/{userId:int}/status")]
    public async Task<IActionResult> UpdateUserStatus(
        int userId,
        [FromBody] UpdateUserStatusRequest request)
    {
        var adminUserIdValue = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(adminUserIdValue, out var adminUserId))
            return Unauthorized();

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        await _adminService.UpdateUserStatusAsync(
            userId,
            request,
            adminUserId,
            ipAddress);

        return NoContent();
    }


    [HttpPut("doctors/{doctorId:int}/application-status")]
    public async Task<IActionResult> UpdateDoctorApplicationStatusAsync(
        int doctorId,
        [FromBody] UpdateDoctorVerificationRequest request)
    {
        var adminUserIdValue = User.FindFirst(
            System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(adminUserIdValue, out var adminUserId))
            return Unauthorized();

        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        await _adminService.UpdateDoctorApplicationStatusAsync(
            doctorId,
            request,
            adminUserId,
            ipAddress);

        return NoContent();
    }
}