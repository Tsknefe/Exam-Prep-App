using System.Security.Claims;

namespace Exam.Api.Security;

public static class ClaimsPrincipalExtensions
{
    public static int GetUserIdOrThrow(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? user.FindFirstValue("sub");
        if (int.TryParse(id, out var uid)) return uid;
        throw new InvalidOperationException("Kullanıcı kimliği bulunamadı.");
    }
}
