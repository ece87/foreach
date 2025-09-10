using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace @foreach
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int toplam2 = 0;
            int toplam = 0;
            int adet = 0;
            int[] sinavlar = { 25, 56, 79, 86, 47, 100, 24, 60, 70, 67 };
            foreach (int s in sinavlar)
            {
                listBox1.Items.Add(s);
                toplam = toplam + s;

            }
            textBox1.Text = toplam.ToString();

            foreach (int s in sinavlar)
            {
                if (s % 4 == 0)
                {
                    listBox2.Items.Add(s);
                    toplam2 = toplam2 + s;
                    adet++;
                }
                textBox1.Text = toplam.ToString();
                textBox2.Text = adet.ToString();
                textBox3.Text = toplam2.ToString();
            }
        }
    }
}

     