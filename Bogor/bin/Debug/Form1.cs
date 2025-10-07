using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Bogor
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
            cmbKelas.Items.Add("Reguler (Ekonomi) ");
            cmbKelas.Items.Add("Bisnis");
            cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKelas.SelectedIndex = 0;

            dtpTanggal.MinDate = DateTime.Today;
            dtpTanggal.Value = DateTime.Today;

            cmbTujuan11.Items.Add("Jakarta => Bogor");
            cmbTujuan11.Items.Add("Bogor => Jakarta");
           
            cmbTujuan11.SelectedIndex = 0;
            
            cmbTujuan11.DropDownStyle = ComboBoxStyle.DropDownList;



            txtRingkasan.Multiline = true;
            txtRingkasan.ReadOnly = true;
            txtRingkasan.ScrollBars = ScrollBars.Vertical;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBeli_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text.Trim();
            string jumlahText = txtJumlah.Text.Trim();
            string tujuan = cmbTujuan11.Text;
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
                cmbTujuan11.Focus();
                return;
            }

            // Tentukan harga berdasarkan kelas
            double harga = 0;
            if (kelas.Contains("Ekonomi")) harga = 6000;
            else if (kelas.Contains("Bisnis")) harga = 11000;
            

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

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNama.Text = "";
            txtJumlah.Text = "";
            cmbKelas.SelectedIndex = 0;
            dtpTanggal.Value = DateTime.Today;
            cmbTujuan11.SelectedText = "";
            txtRingkasan.Text = "";
            
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
