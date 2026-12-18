using System.Security.Claims;
using HRM.Application.Common.Exceptions;

namespace HRM.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue("nameid")
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? user.FindFirstValue("sub");
        if (!Guid.TryParse(raw, out var id))
            throw new UnauthorizedAppException("Authenticated user id is missing.");
        return id;
    }

    public static string GetRole(this ClaimsPrincipal user)
    {
        var role = user.FindFirstValue("role") ?? user.FindFirstValue(ClaimTypes.Role);
        if (string.IsNullOrWhiteSpace(role))
            throw new UnauthorizedAppException("Authenticated user role is missing.");
        return role;
    }

    public static bool IsHrOrAdmin(this ClaimsPrincipal user)
        => user.IsInRole("Admin") || user.IsInRole("HR");
}