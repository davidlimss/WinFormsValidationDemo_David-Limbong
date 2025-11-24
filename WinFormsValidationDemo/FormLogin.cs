using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsValidationDemo.Data;
using WinFormsValidationDemo.Helpers;
using WinFormsValidationDemo.Models;

namespace WinFormsValidationDemo
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            // Inisialisasi UseSystemPasswordChar jika belum diatur di Designer
            // txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Ambil input dan buat DTO LoginRequest
            var request = new LoginRequest
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text
            };

            // 2. Validasi Data Annotations menggunakan Helper
            var results = ValidationHelper.Validate(request);
            if (results.Any())
            {
                // Tampilkan semua pesan error
                string message = string.Join("\n", results.Select(r => r.ErrorMessage));
                MessageBox.Show(message, "Validasi Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Cek ke database jika valid
            using (var db = new AppDbContext())
            {
                // Cari user berdasarkan username dan password
                var user = db.Users.FirstOrDefault(u =>
                    u.Username == request.Username && u.Password == request.Password);

                if (user == null)
                {
                    MessageBox.Show("Username atau password salah", "Login Gagal",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show("Login berhasil!", "Sukses",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            // Lanjutkan ke form utama / dashboard
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Membuka Form Register sebagai dialog
            using (var frm = new FormRegister())
            {
                frm.ShowDialog();
            }
        }
    }
}