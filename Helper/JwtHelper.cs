using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Document_Manager_Frontend.Helper
{
    public static class JwtHelper
    {
        public static IEnumerable<Claim> GetClaims(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            return jwtToken.Claims;
        }

        public static string? GetClaim(string token, string claimType)
        {
            var claims = GetClaims(token);
            return claims.FirstOrDefault(c => c.Type == claimType)?.Value;
        }
    }

}
