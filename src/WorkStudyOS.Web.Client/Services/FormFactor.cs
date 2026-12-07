using WorkStudyOS.Shared.Services;

namespace WorkStudyOS.Web.Client.Services;

public sealed class FormFactor : IFormFactor
{
    public string GetFormFactor() => "WebAssembly";
    public string GetPlatform() => Environment.OSVersion.ToString();
}
