using System.ComponentModel.DataAnnotations;

namespace QuanLyDuAn.API.DTOs.Auth
{
    public class LoginRequestDto
    {
        [Required]
        public string Username { get; set; }

        [Required]
        public string Password { get; set; }
    }
}
