using Microsoft.AspNetCore.Mvc;
using MobikwikRechargeApi.Models;
using MobikwikRechargeApi.Services;
using MobikwikRechargeApi.Services.Interfaces;

namespace MobikwikRechargeApi.Controllers;

[ApiController]
[Route("api/recharge")]
public class RechargeController : ControllerBase
{
    private readonly IRechargeService _service;

    // 👇 CONSTRUCTOR (ye missing hota hai mostly)
    public RechargeController(IRechargeService service)
    {
        _service = service;
    }

    [HttpGet("plans/{operatorId}/{circleId}")]
    public async Task<IActionResult> GetPlans(int operatorId, int circleId)
    {
        var result = await _service.GetRechargePlansAsync(operatorId, circleId);
        return Ok(result);
    }

    [HttpPost("validate")]
    public async Task<IActionResult> ValidateRecharge(ValidationRequest request)
    {
        var result = await _service.ValidateRechargeAsync(request);
        return Ok(result);
    }

}
