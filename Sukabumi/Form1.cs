using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sukabumi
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
            cmbKelas.Items.Add("Bisnis ");
            cmbKelas.SelectedIndex = 0;
            cmbKelas.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpTanggal.MinDate = DateTime.Today;
            dtpTanggal.Value = DateTime.Today;

            cmbtujuan.Items.Add("Jakarta => Sukabumi");
            cmbtujuan.Items.Add("Sukabumi => Jakarta");
            cmbtujuan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbtujuan.SelectedIndex = 0;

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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnBeli_Click_1(object sender, EventArgs e)
        {

            string nama = txtNama.Text.Trim();
            string jumlahText = txtJumlah.Text.Trim();
            string tujuan = cmbtujuan.Text;
            string kelas = cmbKelas.Text;
            DateTime tanggal = dtpTanggal.Value;

           
            if (string.IsNullOrWhiteSpace(nama) || !nama.Replace(" ", "").All(char.IsLetter))
            {
                MessageBox.Show("Nama hanya boleh berisi huruf dan tidak boleh kosong!", " Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNama.Clear();
                txtNama.Focus();
                return;
            }

            
            if (!double.TryParse(jumlahText, out double jumlah) || jumlah <= 0)
            {
                MessageBox.Show("Jumlah hanya boleh angka dan harus lebih dari 0!", " Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtJumlah.Clear();
                txtJumlah.Focus();
                return;
            }

           
            if (string.IsNullOrWhiteSpace(tujuan))
            {
                MessageBox.Show("Silakan pilih tujuan terlebih dahulu!", " Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbtujuan.Focus();
                return;
            }

           
            double harga = 0;
            if (kelas.Contains("Reguler (Ekonomi)")) harga = 67000;
            else if (kelas.Contains("Bisnis")) harga = 230000;
            

            
            double totalharga = harga * jumlah;

           
            txtRingkasan.Text = $"Nama: {nama}\r\n" +
                                $"Kelas: {kelas}\r\n" +
                                $"Tujuan: {tujuan}\r\n" +
                                $"Jumlah: {jumlah} tiket\r\n" +
                                $"Tanggal Berangkat: {tanggal:dd/MM/yyyy}\r\n" +
                                $"Harga Per Tiket: Rp {harga:N0}\r\n" +
                                $"Total: Rp {totalharga:N0}\r\n" +
                                $"Selamat jalan!";
        }

        private void btnReset_Click_1(object sender, EventArgs e)
        {

        }
    }

       
}
