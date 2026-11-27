using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ilk_oyunum_
{
    public partial class Form3 : Form
    {
        public Form3(Image karakter1, Image karakter2)
        {
            InitializeComponent();

            player.Image = karakter1;
            player.SizeMode = PictureBoxSizeMode.Zoom;

            player2.Image = karakter2;
            player2.SizeMode = PictureBoxSizeMode.Zoom;

            canbar1.Value = can1;
            canbar2.Value = can2;

            textBox1.Size = new Size(player.Width + 12, player.Height + 12);
            textBox2.Size = new Size(player2.Width + 12, player2.Height + 12);
        }

        public Form3()
        {

        }

        int x, y, can1 = 100, animasyon = 0;
        int yatay, dikey, can2 = 100, animasyon2 = 0;

        bool dash1 = true, dash2 = true, saldir1 = true, saldir2 = true, kalkan1 = false, kalkan2 = false;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (player.Left < 0) player.Left = 0;
            if (player.Top < 0) player.Top = 0;

            if (player.Right > this.ClientSize.Width)
                player.Left = this.ClientSize.Width - player.Width;

            if (player.Bottom > this.ClientSize.Height)
                player.Top = this.ClientSize.Height - player.Height;

            if (player2.Left < 0) player2.Left = 0;
            if (player2.Top < 0) player2.Top = 0;

            if (player2.Right > this.ClientSize.Width)
                player2.Left = this.ClientSize.Width - player2.Width;

            if (player2.Bottom > this.ClientSize.Height)
                player2.Top = this.ClientSize.Height - player2.Height;

            player.Left += x;
            player.Top += y;

            player2.Left += yatay;
            player2.Top += dikey;

            textBox1.Location = new Point(player.Left - 6, player.Top - 6);
            textBox2.Location = new Point(player2.Left - 6, player2.Top - 6);

            pictureBox1.Location = new Point(
                player.Right - pictureBox1.Width / 4,
                player.Top + (player.Height - pictureBox1.Height) / 2);

            pictureBox2.Location = new Point(
                player2.Right - pictureBox2.Width / 4,
                player2.Top + (player2.Height - pictureBox2.Height) / 2);

            foreach (Control item in this.Controls)
            {
                if (item is Button && item != player)
                {
                    if (player.Bounds.IntersectsWith(item.Bounds))
                    {
                        this.Controls.Remove(item);
                        if (can1 <= 90)
                        {
                            can1 += 10;
                            canbar1.Value = can1;
                        }

                        else
                        {
                            can1 = 100;
                            canbar1.Value = can1;
                        }
                        break;
                    }
                }
            }

            foreach (Control item in this.Controls)
            {
                if (item is Button && item != player)
                {
                    if (player.Bounds.IntersectsWith(item.Bounds))
                    {
                        this.Controls.Remove(item);
                        if (can1 <= 90)
                        {
                            can1 += 10;
                            canbar1.Value = can1;
                        }

                        else
                        {
                            can1 = 100;
                            canbar1.Value = can1;
                        }
                        break;
                    }
                }
            }

            foreach (Control item in this.Controls)
            {
                if (item is Button && item != player)
                {
                    if (player.Bounds.IntersectsWith(item.Bounds))
                    {
                        this.Controls.Remove(item);
                        if (can1 <= 80)
                        {
                            can1 += 20;
                            canbar1.Value = can1;
                        }

                        else
                        {
                            can1 = 100;
                            canbar1.Value = can1;
                        }
                        break;
                    }
                }
            }



            foreach (Control item in this.Controls)
            {
                if (item is Button && item != player2)
                {
                    if (player2.Bounds.IntersectsWith(item.Bounds))
                    {
                        this.Controls.Remove(item);
                        if (can2 <= 90)
                        {
                            can2 += 10;
                            canbar2.Value = can2;
                        }

                        else
                        {
                            can2 = 100;
                            canbar2.Value = can2;
                        }
                        break;
                    }
                }
            }

            foreach (Control item in this.Controls)
            {
                if (item is Button && item != player2)
                {
                    if (player2.Bounds.IntersectsWith(item.Bounds))
                    {
                        this.Controls.Remove(item);
                        if (can2 <= 90)
                        {
                            can2 += 10;
                            canbar2.Value = can2;
                        }

                        else
                        {
                            can2 = 100;
                            canbar2.Value = can2;
                        }
                        break;
                    }
                }
            }

            foreach (Control item in this.Controls)
            {
                if (item is Button && item != player2)
                {
                    if (player2.Bounds.IntersectsWith(item.Bounds))
                    {
                        this.Controls.Remove(item);
                        if (can2 <= 80)
                        {
                            can2 += 20;
                            canbar2.Value = can2;
                        }

                        else
                        {
                            can2 = 100;
                            canbar2.Value = can2;
                        }
                        break;
                    }
                }
            }
        }

        private void player_Click_1(object sender, EventArgs e)
        {

        }

        private void player_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.W) { x = 0; y = -10; }
            if (e.KeyCode == Keys.S) { x = 0; y = 10; }
            if (e.KeyCode == Keys.A) { x = -10; y = 0; }
            if (e.KeyCode == Keys.D) { x = 10; y = 0; }
            if (e.KeyCode == Keys.Q && dash1 == true)
            {
                if (x > 0) x += 40;
                else if (x < 0) x -= 40;
                else if (y > 0) y += 40;
                else if (y < 0) y -= 40;

                player.Left += x;
                player.Top += y;

                Thread.Sleep(40);

                if (x > 0) x += 25;
                else if (x < 0) x -= 25;
                else if (y > 0) y += 25;
                else if (y < 0) y -= 25;

                player.Left += x;
                player.Top += y;

                Thread.Sleep(20);

                if (x > 0) x += 15;
                else if (x < 0) x -= 15;
                else if (y > 0) y += 15;
                else if (y < 0) y -= 15;

                player.Left += x;
                player.Top += y;

                Thread.Sleep(5);

                if (x > 0) x -= 80;
                else if (x < 0) x += 80;
                else if (y > 0) y -= 80;
                else if (y < 0) y += 80;
                dash1 = false;
            }
            if (e.KeyCode == Keys.E && saldir1 == true && kalkan2 == false)
            {
                foreach (Control item in this.Controls)
                {
                    if (item is PictureBox && item != player)
                    {
                        if (pictureBox1.Bounds.IntersectsWith(player2.Bounds))
                        {
                            animasyon = 0;
                            timer5.Start();
                            can2 -= 20;
                            if (can2 <= 0)
                            {
                                Form4 frm4 = new Form4();
                                frm4.Show();
                                this.Close();
                                break;
                            }
                            canbar2.Value = can2;
                            saldir1 = false;
                            break;
                        }
                    }
                }
            }

            if (e.KeyCode == Keys.R)
            {
                kalkan1 = true;
                textBox1.Visible = true;
            }


            if (e.KeyCode == Keys.I) { yatay = 0; dikey = -10; }
            if (e.KeyCode == Keys.K) { yatay = 0; dikey = 10; }
            if (e.KeyCode == Keys.J) { yatay = -10; dikey = 0; }
            if (e.KeyCode == Keys.L) { yatay = 10; dikey = 0; }
            if (e.KeyCode == Keys.U && dash2 == true)
            {
                if (yatay > 0) yatay += 40;
                else if (yatay < 0) yatay -= 40;
                else if (dikey > 0) dikey += 40;
                else if (dikey < 0) dikey -= 40;

                player2.Left += yatay;
                player2.Top += dikey;

                Thread.Sleep(40);

                if (yatay > 0) yatay += 25;
                else if (yatay < 0) yatay -= 25;
                else if (dikey > 0) dikey += 25;
                else if (dikey < 0) dikey -= 25;

                player2.Left += yatay;
                player2.Top += dikey;

                Thread.Sleep(20);

                if (yatay > 0) yatay += 15;
                else if (yatay < 0) yatay -= 15;
                else if (dikey > 0) dikey += 15;
                else if (dikey < 0) dikey -= 15;

                player2.Left += yatay;
                player2.Top += dikey;

                Thread.Sleep(5);

                if (yatay > 0) yatay -= 80;
                else if (yatay < 0) yatay += 80;
                else if (dikey > 0) dikey -= 80;
                else if (dikey < 0) dikey += 80;
                dash2 = false;
            }

            if (e.KeyCode == Keys.O && saldir2 == true && kalkan1 == false)
            {
                foreach (Control item in this.Controls)
                {
                    if (item is PictureBox && item != player2)
                    {
                        if (pictureBox2.Bounds.IntersectsWith(player.Bounds))
                        {
                            animasyon2 = 0;
                            timer6.Start();
                            can1 -= 20;
                            if (can1 <= 0)
                            {
                                Form6 frm6 = new Form6();
                                frm6.Show();
                                this.Close();
                                break;
                            }
                            canbar1.Value = can1;
                            saldir2 = false;
                            break;
                        }
                    }
                }
            }

            if (e.KeyCode == Keys.H)
            {
                kalkan2 = true;
                textBox2.Visible = true;
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void Form3_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void player_KeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }

        private void player2_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.I) { yatay = 0; dikey = -10; }
            if (e.KeyCode == Keys.K) { yatay = 0; dikey = 10; }
            if (e.KeyCode == Keys.J) { yatay = -10; dikey = 0; }
            if (e.KeyCode == Keys.L) { yatay = 10; dikey = 0; }
            if (e.KeyCode == Keys.U)
            {
                if (yatay > 0) yatay += 40;
                else if (yatay < 0) yatay -= 40;
                else if (dikey > 0) dikey += 40;
                else if (dikey < 0) dikey -= 40;

                player2.Left += yatay;
                player2.Top += dikey;

                Thread.Sleep(40);

                if (yatay > 0) yatay += 25;
                else if (yatay < 0) yatay -= 25;
                else if (dikey > 0) dikey += 25;
                else if (dikey < 0) dikey -= 25;

                player2.Left += yatay;
                player2.Top += dikey;

                Thread.Sleep(20);

                if (yatay > 0) yatay += 15;
                else if (yatay < 0) yatay -= 15;
                else if (dikey > 0) dikey += 15;
                else if (dikey < 0) dikey -= 15;

                player2.Left += yatay;
                player2.Top += dikey;

                Thread.Sleep(5);

                if (yatay > 0) yatay -= 80;
                else if (yatay < 0) yatay += 80;
                else if (dikey > 0) dikey -= 80;
                else if (dikey < 0) dikey += 80;
                dash2 = false;
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            if (dash1 == false) dash1 = true;
            if (dash2 == false) dash2 = true;

            if (saldir1 == false) saldir1 = true;
            if (saldir2 == false) saldir2 = true;
        }

        private void player2_Click(object sender, EventArgs e)
        {

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            if (kalkan1) { kalkan1 = false; textBox1.Visible = false; }
            if (kalkan2) { kalkan2 = false; textBox2.Visible = false; }
        }
        Button buton = new Button();
        Random yer = new Random();
        Button buton2 = new Button();
        Random yer2 = new Random();
        Button buton3 = new Button();
        Random yer3 = new Random();

        private void timer4_Tick(object sender, EventArgs e)
        {
            buton.Size = new Size(35, 35);
            buton.BackColor = Color.Yellow;
            buton.Location = new Point(
                yer.Next(this.ClientSize.Width - 15),
                yer.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton);

            buton2.Size = new Size(35, 35);
            buton2.BackColor = Color.Green;
            buton2.Location = new Point(
                yer2.Next(this.ClientSize.Width - 15),
                yer2.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton2);

            buton3.Size = new Size(35, 35);
            buton3.BackColor = Color.Red;
            buton3.Location = new Point(
                yer3.Next(this.ClientSize.Width - 15),
                yer3.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton3);
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void timer5_Tick(object sender, EventArgs e)
        {
            if (animasyon == 0)
            {
                pictureBox1.Image = Image.FromFile("1.png");
                animasyon += 1;
            }
            else if (animasyon == 1)
            {
                pictureBox1.Image = Image.FromFile("2.png");
                animasyon += 1;
            }
            else if (animasyon == 2)
            {
                pictureBox1.Image = Image.FromFile("3.png");
                animasyon += 1;
            }
            else if (animasyon == 3)
            {
                pictureBox1.Image = Image.FromFile("Diamond_Sword.png");
                timer5.Stop();
            }
        }

        private void timer6_Tick(object sender, EventArgs e)
        {
            if (animasyon2 == 0)
            {
                pictureBox2.Image = Image.FromFile("1.png");
                animasyon2 += 1;
            }
            else if (animasyon2 == 1)
            {
                pictureBox2.Image = Image.FromFile("2.png");
                animasyon2 += 1;
            }
            else if (animasyon2 == 2)
            {
                pictureBox2.Image = Image.FromFile("3.png");
                animasyon2 += 1;
            }
            else if (animasyon2 == 3)
            {
                pictureBox2.Image = Image.FromFile("Diamond_Sword.png");
                timer6.Stop();
            }
    }
}
}