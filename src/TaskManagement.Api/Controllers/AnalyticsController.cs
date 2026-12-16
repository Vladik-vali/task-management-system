using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TaskManagement.Contracts;
using System;
using System.Threading.Tasks;

namespace TaskManagement.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _analyticsService;

    public AnalyticsController(IAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<ProjectAnalyticsDto>> GetProjectAnalytics(Guid projectId)
    {
        return Ok(await _analyticsService.GetProjectAnalyticsAsync(projectId));
    }
}
