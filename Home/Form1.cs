using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCirebon_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = @"D:\Form\Karcis\Project\bin\Debug\Project.exe"
            });
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = @"D:\Form\Karcis\Bandung\bin\Debug\Bandung.exe"
            });
        }

        private void btnBogor_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = @"D:\Form\Karcis\Bogor\bin\Debug\Bogor.exe"
            });
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = @"D:\Form\Karcis\Sukabumi\bin\Debug\Sukabumi.exe"
            });
        }

        private void btnTasik_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = @"D:\Form\Karcis\Tasikmalaya\bin\Debug\Tasikmalaya.exe"
            });
        }
    }
}
