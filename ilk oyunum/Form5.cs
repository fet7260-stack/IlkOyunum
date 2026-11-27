using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ilk_oyunum_
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 frm3 = new Form3(pictureBox1.Image, pictureBox2.Image);
            frm3.Show();
            this.Hide();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile("Taha'nın kedisi.jpg");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile("Taha2cat.jpg");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            pictureBox1.Image = Image.FromFile("Tha.jpg");
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            pictureBox2.Image = Image.FromFile("Taha'nın kedisi.jpg");
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            pictureBox2.Image = Image.FromFile("Taha2cat.jpg");
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            pictureBox2.Image = Image.FromFile("Tha.jpg");
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
        }
    }
}
