using Kit_Fitness_Api.Models.Auth;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Kit_Fitness_Api.Security
{
    public class JwtTokenProvider
    {
        private readonly IConfiguration _config;

        public JwtTokenProvider(IConfiguration config)
        {
            _config = config;
        }

        public string GenerateAccessToken(Account account)
        {
            var key = _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT key not configured");
            var issuer = _config["Jwt:Issuer"] ?? "KitFitness";
            var audience = _config["Jwt:Audience"] ?? "KitFitnessClients";
            var minutes = int.TryParse(_config["Jwt:AccessTokenExpirationMinutes"], out var m) ? m : 60;

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, account.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, account.Email ?? string.Empty),
                new Claim("accountId", account.Id.ToString())
            };

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(minutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public RefreshToken GenerateRefreshToken(long accountId)
        {
            var days = int.TryParse(_config["Jwt:RefreshTokenExpirationDays"], out var d) ? d : 7;

            // Generate a secure random token
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            var token = Convert.ToBase64String(randomBytes);

            return new RefreshToken
            {
                AccountId = accountId,
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddDays(days),
                Revoked = false,
                CreatedAt = DateTime.UtcNow
            };
        }

        public ClaimsPrincipal? ValidateToken(string token)
        {
            try
            {
                var key = _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT key not configured");
                var issuer = _config["Jwt:Issuer"] ?? "KitFitness";
                var audience = _config["Jwt:Audience"] ?? "KitFitnessClients";

                var tokenHandler = new JwtSecurityTokenHandler();
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                    ValidateIssuer = true,
                    ValidIssuer = issuer,
                    ValidateAudience = true,
                    ValidAudience = audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out var validatedToken);
                return principal;
            }
            catch
            {
                return null;
            }
        }

        public long? GetUserId(ClaimsPrincipal principal)
        {
            var claim = principal.FindFirst(ClaimTypes.NameIdentifier)
                        ?? principal.FindFirst(JwtRegisteredClaimNames.Sub)
                        ?? principal.FindFirst("accountId");

            if (claim != null && long.TryParse(claim.Value, out long userId))
            {
                return userId;
            }
            return null;
        }

        public long? GetUserId(string token)
        {
            var principal = ValidateToken(token);
            if (principal == null) return null;
            return GetUserId(principal);
        }

        public string? GetUserName(ClaimsPrincipal principal)
        {
            return principal.FindFirst(ClaimTypes.Name)?.Value
                   ?? principal.FindFirst(JwtRegisteredClaimNames.Name)?.Value
                   ?? principal.FindFirst("name")?.Value
                   ?? principal.FindFirst(ClaimTypes.Email)?.Value;
        }

        public string? GetUserName(string token)
        {
            var principal = ValidateToken(token);
            if (principal == null) return null;
            return GetUserName(principal);
        }
    }
}
