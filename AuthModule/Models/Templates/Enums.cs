using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AuthModule.Models.Templates
{
    public enum UserStatus
    {
        Active,
        Inactive,
        Suspended
    }

    public enum SessionType
    {
        Inicio,
        Cierre
    }
}