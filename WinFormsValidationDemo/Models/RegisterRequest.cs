using System.ComponentModel.DataAnnotations;

namespace WinFormsValidationDemo.Models
{
    public class RegisterRequest
    {
        [Required(ErrorMessage = "Username wajib diisi")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Username 3-50 karakter")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Email wajib diisi")]
        [EmailAddress(ErrorMessage = "Format email tidak valid")]
        [StringLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password wajib diisi")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password minimal 6 karakter")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Konfirmasi password wajib diisi")]
        [Compare("Password", ErrorMessage = "Konfirmasi password tidak sama dengan password")]
        public string ConfirmPassword { get; set; } // Ini khusus DTO

        [Required(ErrorMessage = "Nama lengkap wajib diisi")]
        [StringLength(100, ErrorMessage = "Nama maksimal 100 karakter")]
        public string FullName { get; set; }

        [Range(10, 120, ErrorMessage = "Umur harus antara 10 dan 120")]
        public int? Age { get; set; }
    }
}