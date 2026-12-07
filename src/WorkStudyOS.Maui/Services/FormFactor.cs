using WorkStudyOS.Shared.Services;

namespace WorkStudyOS.Maui.Services;

public sealed class FormFactor : IFormFactor
{
    public string GetFormFactor() => DeviceInfo.Idiom.ToString();
    public string GetPlatform() => $"{DeviceInfo.Platform} - {DeviceInfo.VersionString}";
}
