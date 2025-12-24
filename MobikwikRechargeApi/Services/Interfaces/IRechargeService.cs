using MobikwikRechargeApi.Models;

namespace MobikwikRechargeApi.Services.Interfaces;

public interface IRechargeService
{
    Task<string> GetRechargePlansAsync(int operatorId, int circleId);

    Task<string> ValidateRechargeAsync(ValidationRequest request);

}


