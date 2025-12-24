using System;
using System.Security.Cryptography;
using System.Text;

namespace MobikwikRechargeApi.Helpers;

public static class ChecksumHelper
{
    public static string Generate(string data, string secret)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var dataBytes = Encoding.UTF8.GetBytes(data);

        using var hmac = new HMACSHA256(keyBytes);
        var hash = hmac.ComputeHash(dataBytes);

        return Convert.ToBase64String(hash);
    }
}

