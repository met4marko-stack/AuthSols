using System;
using AuthModule.Models.Templates;

namespace AuthModule.Models;

public class UserSession : Params
{
    public SessionType Type { get; set; }
    public DateTime Date { get; set; }

    public User User { get; set; }
    public int UserId { get; set; }
}