using WorkStudyOS.Shared.Services;

namespace WorkStudyOS.Web.Services;

public sealed class FormFactor : IFormFactor
{
    public string GetFormFactor() => "Web";
    public string GetPlatform() => Environment.OSVersion.ToString();
}
