using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZKCleanAuth.Domain.Common;
using ZKCleanAuth.Domain.ValueObjects;

namespace ZKCleanAuth.Domain.Entities
{
    public class User : BaseEntity
    {
        protected User() { }
        public User(string username, Email email, string passwordHash, string role = "User")
        {
            Username = username;
            Email = email;
            PasswordHash = passwordHash;
            Role = role;
        }
        public string Username { get; private set; }
        public Email Email { get; private set; }
        public string PasswordHash { get; private set; }

        public string Role { get; private set; }


        public void ChangePassword(string newHashedPassword)
        {
            PasswordHash = newHashedPassword;
        }

        public void ChangeRole(string newRole)
        {
            Role = newRole;
        }
    }
}
