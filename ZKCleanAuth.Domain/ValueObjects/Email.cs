using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ZKCleanAuth.Domain.ValueObjects
{
    public sealed class Email
    {
        private static readonly Regex _emailRegex = new Regex(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public string Value { get; }
        private Email() { }
        private Email(string value)
        {
            if (!_emailRegex.IsMatch(value))
                throw new ArgumentException("Invalid email format", nameof(value));

            Value = value;
        }

        public static Email Create(string email) => new Email(email);

        public override string ToString() => Value;

        public override bool Equals(object? obj)
        {
            return obj is Email email && Value.Equals(email.Value, StringComparison.OrdinalIgnoreCase);
        }

        public override int GetHashCode() => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

        public static implicit operator string(Email email) => email.Value;
    }
}
