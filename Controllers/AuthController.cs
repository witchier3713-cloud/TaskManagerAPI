using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;
using TaskManagerApi.Services;
namespace TaskManagerApi.Controllers;
[ApiController][Route("api/[controller]")]
public class AuthController(AppDbContext db,TokenService tokens,IPasswordHasher<AppUser> hasher):ControllerBase
{
 [HttpPost("register")] public async Task<ActionResult<AuthResponse>> Register(RegisterRequest req)
 {
  var email=req.Email.Trim().ToLowerInvariant(); var name=req.UserName.Trim();
  if(await db.Users.AnyAsync(u=>u.Email==email||u.UserName==name)) return Conflict(new{message="Email or username already registered."});
  var user=new AppUser{UserName=name,Email=email}; user.PasswordHash=hasher.HashPassword(user,req.Password); db.Users.Add(user); await db.SaveChangesAsync();
  var (token,exp)=tokens.CreateToken(user); return Ok(new AuthResponse(user.Id,user.UserName,user.Email,token,exp));
 }
 [HttpPost("login")] public async Task<ActionResult<AuthResponse>> Login(LoginRequest req)
 {
  var user=await db.Users.SingleOrDefaultAsync(u=>u.Email==req.Email.Trim().ToLowerInvariant());
  if(user is null||hasher.VerifyHashedPassword(user,user.PasswordHash,req.Password)==PasswordVerificationResult.Failed) return Unauthorized(new{message="Invalid email or password."});
  var (token,exp)=tokens.CreateToken(user); return Ok(new AuthResponse(user.Id,user.UserName,user.Email,token,exp));
 }
}
