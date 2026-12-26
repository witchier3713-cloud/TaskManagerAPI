using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TaskManagerApi.Models;
namespace TaskManagerApi.Services;
public class TokenService(IConfiguration config)
{
 public (string Token,DateTime ExpiresAtUtc) CreateToken(AppUser user)
 {
  var expiry=DateTime.UtcNow.AddMinutes(double.Parse(config["Jwt:ExpiryMinutes"]??"60"));
  var claims=new[]{new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),new Claim(ClaimTypes.Name,user.UserName),new Claim(ClaimTypes.Email,user.Email)};
  var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
  var token=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],claims,expires:expiry,signingCredentials:new SigningCredentials(key,SecurityAlgorithms.HmacSha256));
  return (new JwtSecurityTokenHandler().WriteToken(token),expiry);
 }
}
