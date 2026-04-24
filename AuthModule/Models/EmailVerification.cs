using System;
using AuthModule.Models.Templates;

namespace AuthModule.Models;

public class EmailVerification : Params
{
    public string Code { get; set; }
    public DateTime SentAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool IsUsed { get; set; }
    public int Attempts { get; set; }

    public User User { get; set; }
    public int UserId { get; set; }
}