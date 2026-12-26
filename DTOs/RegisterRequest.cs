using System.ComponentModel.DataAnnotations;
namespace TaskManagerApi.DTOs;
public class RegisterRequest { [Required,MinLength(3),MaxLength(40)] public string UserName {get;set;}=string.Empty; [Required,EmailAddress,MaxLength(120)] public string Email {get;set;}=string.Empty; [Required,MinLength(8),MaxLength(100)] public string Password {get;set;}=string.Empty; }
