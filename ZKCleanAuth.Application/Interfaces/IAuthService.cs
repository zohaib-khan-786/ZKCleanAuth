using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZKCleanAuth.Domain.Entities;

namespace ZKCleanAuth.Application.Interfaces
{
    public interface IAuthService
    {
        string GenerateToken(User user);
        bool VerifyPassword(string plainPassword, string hashedPassword);
        string HashPassword(string plainPassword);
        bool ValidateToken(string token);
    }
}
