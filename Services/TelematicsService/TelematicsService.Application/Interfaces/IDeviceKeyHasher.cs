namespace TelematicsService.Application.Interfaces;

public interface IDeviceKeyHasher
{
    string Hash(string deviceKey);
}
