using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace RegisterAndLoginApp.Models
{
    public class UserModel
    {

        public int Id { get; set; }
        public string Username { get; set; }

        public string Password { get; set; }

        public byte[] Salt { get; set; }

        public string Email { get; set; }   

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public int Age { get; set; }

        public string State { get; set; }

        public string Sex { get; set; }

        public string Role { get; set; } = "Standard";

        public void SetPassword(string password)
        {
            Salt = RandomNumberGenerator.GetBytes(16);

            Password = Convert.ToBase64String(
                KeyDerivation.Pbkdf2(
                    password: password,
                    salt: Salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 10000,
                    numBytesRequested: 32
                )
            );
        }
        public bool VerifyPassword(string password)
        {
            string hashed = Convert.ToBase64String(
                KeyDerivation.Pbkdf2(
                    password: password,
                    salt: Salt,
                    prf: KeyDerivationPrf.HMACSHA256,
                    iterationCount: 10000,
                    numBytesRequested: 32
                )
            );
            return hashed == Password;
        }  

    }
}
