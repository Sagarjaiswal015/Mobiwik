using System;
namespace MobikwikRechargeApi.Models;

public class ValidationRequest
{
    public string uid { get; set; }
    public string password { get; set; }
    public string amt { get; set; }
    public string cir { get; set; }
    public string cn { get; set; }
    public string op { get; set; }
    public object adParams { get; set; } = new { };
}


