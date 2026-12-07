namespace WorkStudyOS.Shared.Services;

/// <summary>
/// Platform abstraction from the Microsoft MAUI Blazor Hybrid + Web App pattern.
/// Lets shared Razor components adapt subtly between Web, Android, and iOS
/// without taking a hard dependency on MAUI or browser APIs.
/// </summary>
public interface IFormFactor
{
    string GetFormFactor();
    string GetPlatform();
}
