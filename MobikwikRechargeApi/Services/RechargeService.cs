using System.Net.Http;
using System.Text;
using Microsoft.Extensions.Configuration;
using MobikwikRechargeApi.Helpers;
using MobikwikRechargeApi.Models;
using MobikwikRechargeApi.Services.Interfaces;
using Newtonsoft.Json;

namespace MobikwikRechargeApi.Services;

public class RechargeService : IRechargeService
{
    // ✅ STEP 1: Declare fields
    private readonly IConfiguration _config;
    private readonly HttpClient _client;

    // ✅ STEP 2: Constructor me initialize
    public RechargeService(IConfiguration config)
    {
        _config = config;
        _client = new HttpClient();
    }

    // ✅ STEP 3: Use them
    public async Task<string> GetRechargePlansAsync(int operatorId, int circleId)
    {
        var baseUrl = _config["Mobikwik:BaseUrl"];
        var url = $"{baseUrl}/recharge/v1/rechargePlansAPI/{operatorId}/{circleId}";

        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Add("X-MClient", "14");

        var response = await _client.SendAsync(request);
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> ValidateRechargeAsync(ValidationRequest req)
    {
        var baseUrl = _config["Mobikwik:BaseUrl"];
        var secretKey = _config["Mobikwik:SecretKey"];

        // 🔴 EXACT request body (NO spaces, NO new lines)
        var requestBody =
            $"{{\"uid\":\"{req.uid}\"," +
            $"\"password\":\"{req.password}\"," +
            $"\"amt\":\"{req.amt}\"," +
            $"\"cir\":\"{req.cir}\"," +
            $"\"cn\":\"{req.cn}\"," +
            $"\"op\":\"{req.op}\"," +
            $"\"adParams\":{{}}}}";

        // 🔐 Generate checksum on EXACT same string
        var checksum = ChecksumHelper.Generate(requestBody, secretKey);

        var httpRequest = new HttpRequestMessage(
            HttpMethod.Post,
            $"{baseUrl}/recharge/v1/retailerValidation"
        );

        httpRequest.Content = new StringContent(
            requestBody,
            Encoding.UTF8,
            "application/json"
        );

        // 🔥 REQUIRED HEADERS
        httpRequest.Headers.Add("checksum", checksum);
        httpRequest.Headers.Add("X-MClient", "14");

        var response = await _client.SendAsync(httpRequest);
        return await response.Content.ReadAsStringAsync();
    }
}