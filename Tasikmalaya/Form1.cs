using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tasikmalaya
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InisialisasiKelas();
        }
        private void InisialisasiKelas()
        {
            cmbKelas.Items.Add("Reguler (Ekonomi)");
            cmbKelas.Items.Add("Bisnis ");
            cmbKelas.Items.Add("Eksekutif ");
            cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpTanggal.MinDate = DateTime.Today;
            dtpTanggal.Value = DateTime.Today;


            cmbKelas.SelectedIndex = 0;

            cmbtujuan.Items.Add("Jakarta => Tasikmalaya");
            cmbtujuan.Items.Add("Tasikmalaya => Jakarta");

            cmbtujuan.SelectedIndex = 0;
            cmbtujuan.DropDownStyle = ComboBoxStyle.DropDownList;


            txtRingkasan.Multiline = true;
            txtRingkasan.ReadOnly = true;
            txtRingkasan.ScrollBars = ScrollBars.Vertical;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBeli_Click(object sender, EventArgs e)
        {
            


        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNama.Text = "";
            txtJumlah.Text = "";
            cmbKelas.SelectedIndex = 0;
            dtpTanggal.Value = DateTime.Today;
            txtRingkasan.Text = "";
            cmbtujuan.SelectedIndex = 0;
            
        }

        private void btnBeli_Click_1(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string jumlahText = txtJumlah.Text.Trim();
            string tujuan = cmbtujuan.Text;
            string kelas = cmbKelas.Text;
            DateTime tanggal = dtpTanggal.Value;

            // Validasi Nama (boleh spasi, hanya huruf)
            if (string.IsNullOrWhiteSpace(nama) || !nama.Replace(" ", "").All(char.IsLetter))
            {
                MessageBox.Show("Nama hanya boleh berisi huruf dan tidak boleh kosong!", " Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNama.Clear();
                txtNama.Focus();
                return;
            }

            // Validasi Jumlah
            if (!double.TryParse(jumlahText, out double jumlah) || jumlah <= 0)
            {
                MessageBox.Show("Jumlah hanya boleh angka dan harus lebih dari 0!", " Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtJumlah.Clear();
                txtJumlah.Focus();
                return;
            }

            // Validasi Tujuan
            if (string.IsNullOrWhiteSpace(tujuan))
            {
                MessageBox.Show("Silakan pilih tujuan terlebih dahulu!", " Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbtujuan.Focus();
                return;
            }

            // Tentukan harga berdasarkan kelas
            double harga = 0;
            if (kelas.Contains("Ekonomi")) harga = 60000;
            else if (kelas.Contains("Bisnis")) harga = 228000;
            else if (kelas.Contains("Eksekutif")) harga = 350000;

            // Hitung total
            double totalharga = harga * jumlah;

            // Tampilkan ringkasan
            txtRingkasan.Text = $"Nama: {nama}\r\n" +
                                $"Kelas: {kelas}\r\n" +
                                $"Tujuan: {tujuan}\r\n" +
                                $"Jumlah: {jumlah} tiket\r\n" +
                                $"Tanggal Berangkat: {tanggal:dd/MM/yyyy}\r\n" +
                                $"Harga Per Tiket: Rp {harga:N0}\r\n" +
                                $"Total: Rp {totalharga:N0}\r\n" +
                                $"Selamat jalan!";
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
