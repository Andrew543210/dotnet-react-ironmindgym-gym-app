using IronMindGym.Models;

namespace IronMindGym.Contracts;

public sealed record CsrfTokenResponse(string Token);

public sealed record SessionResponse(int Id, string Username, string Email, string TimeZone, bool SetupComplete, Language? Language);
