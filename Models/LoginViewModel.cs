using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace RegisterAndLoginApp.Models
{
    public class LoginViewModel
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
