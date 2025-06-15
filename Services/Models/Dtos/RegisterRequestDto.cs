using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Models.Dtos
{
    public class RegisterRequestDto
    {
        [Required]
        [EmailAddress]
        [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "Email must not have leading or trailing spaces.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [RegularExpression(@"^\S(.*\S)?$", ErrorMessage = "Password must not have leading or trailing spaces.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^\S+$", ErrorMessage = "Username cannot contain spaces.")]
        public string UserName { get; set; } = string.Empty;
    }
}
