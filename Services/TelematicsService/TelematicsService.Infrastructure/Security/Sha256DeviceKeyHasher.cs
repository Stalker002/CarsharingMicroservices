using System.Security.Cryptography;
using System.Text;
using TelematicsService.Application.Interfaces;

namespace TelematicsService.Infrastructure.Security;

public class Sha256DeviceKeyHasher : IDeviceKeyHasher
{
    public string Hash(string deviceKey)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(deviceKey.Trim()));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
