using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsValidationDemo.Data;
using WinFormsValidationDemo.Helpers;
using WinFormsValidationDemo.Models;

namespace WinFormsValidationDemo
{
    public partial class FormRegister : Form
    {
        public FormRegister()
        {
            InitializeComponent();
            // Inisialisasi UseSystemPasswordChar jika belum diatur di Designer
            // txtPassword.UseSystemPasswordChar = true; 
            // txtConfirmPassword.UseSystemPasswordChar = true;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // 1. Ambil input dan buat DTO RegisterRequest
            var request = new RegisterRequest
            {
                Username = txtUsername.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text,
                ConfirmPassword = txtConfirmPassword.Text,
                FullName = txtFullName.Text.Trim()
            };

            if (int.TryParse(txtAge.Text, out int age))
            {
                request.Age = age;
            }

            // 2. Validasi Data Annotations menggunakan Helper
            var results = ValidationHelper.Validate(request);

            if (results.Any())
            {
                // Tampilkan semua pesan error yang dikumpulkan
                string message = string.Join("\n", results.Select(r => r.ErrorMessage));
                MessageBox.Show(message, "Validasi Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Simpan ke database jika valid
            using (var db = new AppDbContext())
            {
                // Cek ketersediaan Username atau Email (Business Logic Validation)
                bool exists = db.Users.Any(u => u.Username == request.Username || u.Email == request.Email);
                if (exists)
                {
                    MessageBox.Show("Username atau email sudah digunakan",
                        "Registrasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Mapping DTO ke Model User
                var user = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    Password = request.Password, // Catatan: Harusnya di-hash
                    FullName = request.FullName,
                    Age = request.Age,
                    CreatedAt = DateTime.Now
                };

                db.Users.Add(user);
                db.SaveChanges();
            }

            MessageBox.Show("Registrasi berhasil!", "Sukses",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}