using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using SharedModels.Enums;

namespace BiblioWebAPI2.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private static readonly HashSet<string> _revokedTokens = new();

    public AuthController(IConfiguration config) => _config = config;

    /// <summary>
    /// Génère un token JWT avec un rôle (Admin ou Emprunteur).
    /// </summary>
    /// <param name="role">Rôle de l’utilisateur (par défaut : Emprunteur).</param>
    /// <returns>Retourne le token JWT, le rôle associé et la date d’expiration.</returns>
    [HttpPost("login")]
    public IActionResult Login([FromQuery] UserRole role = UserRole.Emprunteur)
    {
        var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"] ?? "");
        var handler = new JwtSecurityTokenHandler();
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, "Moi"),
            new Claim(ClaimTypes.Role, role.ToString())
        };

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(3),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        };

        var token = handler.CreateToken(descriptor);
        var jwt = handler.WriteToken(token);

        return Ok(new { token = jwt, role, expires = descriptor.Expires });
    }

    /// <summary>
    /// Révoque le token JWT actuel pour empêcher toute réutilisation.
    /// </summary>
    /// <returns>Message confirmant la révocation du token.</returns>
    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        var header = HttpContext.Request.Headers["Authorization"].ToString();
        var token = header.Replace("Bearer ", "", StringComparison.OrdinalIgnoreCase);

        if (!string.IsNullOrEmpty(token))
        {
            _revokedTokens.Add(token);
            Console.WriteLine($"Token révoqué : {token[..20]}...");
        }

        return Ok(new { message = "Token révoqué et invalidé." });
    }

    /// <summary>
    /// Vérifie si un token donné est révoqué.
    /// </summary>
    /// <param name="token">Le token à vérifier.</param>
    /// <returns>True si le token est révoqué, sinon False.</returns>
    public static bool IsTokenRevoked(string token) => _revokedTokens.Contains(token);
}




