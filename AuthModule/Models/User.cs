using System;
using System.Collections.Generic;
using AuthModule.Models.Templates;

namespace AuthModule.Models;


public class User : Params
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Name { get; set; }
    public string FatherName { get; set; }
    public string MotherName { get; set; }
    public string Ci { get; set; }
    public UserStatus Status { get; set; }
    public DateTime LastActive { get; set; }
    public string GoogleId { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Nationality { get; set; }
    public string Occupation { get; set; }
    public byte[] PasswordHash { get; set; } = default!;
    public byte[] PasswordSalt { get; set; } = default!;

    public virtual ICollection<UserSession> UserSessions { get; set; }
    public virtual ICollection<EmailVerification> EmailVerifications { get; set; }
    public virtual ICollection<UserRol> UserRoles { get; set; }
}