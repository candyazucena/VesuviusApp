using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace VesuviusApp.Client.Pages.Login
{
    public static class LoginUtils
    {
        public static string Sha256_hash(string value)
        {
            StringBuilder Sb = new StringBuilder();
            using (var hash = SHA256.Create())
            {
                Encoding enc = Encoding.UTF8;
                byte[] result = hash.ComputeHash(enc.GetBytes(value));

                foreach (byte b in result)
                    Sb.Append(b.ToString("x2"));
            }
            return Sb.ToString().ToUpperInvariant();
        }

        public static IEnumerable<string> PasswordStrength(string pw)
        {
            if (string.IsNullOrWhiteSpace(pw))
            {
                yield return "Password is required!";
                yield break;
            }
            if (pw.Length < 8)
                yield return "La contraseña debe tener al menos una longitud de 8";
            if (!Regex.IsMatch(pw, @"[A-Z]"))
                yield return "La contraseña debe contener al menos una letra mayúscula";
            if (!Regex.IsMatch(pw, @"[a-z]"))
                yield return "La contraseña debe contener al menos una letra minúscula";
            if (!Regex.IsMatch(pw, @"[0-9]"))
                yield return "La contraseña debe contener al menos un dígito";
        }
    }
}
