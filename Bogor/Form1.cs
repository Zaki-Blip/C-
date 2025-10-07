using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
            cmbKelas.Items.Add("Reguler (Ekonomi) = Rp 50.000");
            cmbKelas.Items.Add("Bisnis = Rp 100.000");
            cmbKelas.Items.Add("Eksekutif = Rp 150.000");

            dtpTanggal.MinDate = DateTime.Today;
            dtpTanggal.Value = DateTime.Today;


            cmbKelas.SelectedIndex = 0;


            txtRingkasan.Multiline = true;
            txtRingkasan.ReadOnly = true;
            txtRingkasan.ScrollBars = ScrollBars.Vertical;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnBeli_Click(object sender, EventArgs e)
        {
            if (txtNama.Text == "")
            {
                MessageBox.Show("Nama harus diisi!");
                return;
            }

            if (!int.TryParse(txtJumlah.Text, out int jumlah) || jumlah < 1)
            {
                MessageBox.Show("Jumlah tiket harus angka lebih dari 0!");
                return;
            }

            // Proses pembelian
            string kelas = cmbKelas.Text;
            int harga = 0;
            DateTime tanggal = dtpTanggal.Value;
            if (kelas.Contains("Ekonomi")) harga = 50000;
            else if (kelas.Contains("Bisnis")) harga = 100000;
            else if (kelas.Contains("Eksekutif")) harga = 150000;

            int total = harga * jumlah;

            // Tampilkan hasil (tetap menggunakan txtRingkasan)
            txtRingkasan.Text = $"Nama: {txtNama.Text}\r\n" +
                               $"Kelas: {kelas}\r\n" +
                               $"Jumlah: {jumlah} tiket\r\n" +
                               $"Tanggal Berangkat : {tanggal:dd/MM/yyyy}\r\n" +
                               $"Total: Rp {total:N0}\r\n" +
                               $"Selamat Jalan";


        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtNama.Text = "";
            txtJumlah.Text = "";
            cmbKelas.SelectedIndex = 0;
            dtpTanggal.Value = DateTime.Today;
            txtRingkasan.Text = "";
        }
    }
}
