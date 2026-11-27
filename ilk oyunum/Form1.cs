using System.Numerics;

namespace ilk_oyunum_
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

        private void player_Click(object sender, EventArgs e)
        {

        }
        int x, y, score, boyut1 = 70;

        private void player_KeyDown(object sender, KeyEventArgs e)
        {
            player.BackColor = Color.Pink;
            if (e.KeyCode == Keys.W) { x = 0; y = -10; }
            if (e.KeyCode == Keys.S) { x = 0; y = 10; }
            if (e.KeyCode == Keys.A) { x = -10; y = 0; }
            if (e.KeyCode == Keys.D) { x = 10; y = 0; }
            if (e.KeyCode == Keys.Escape) 
            {
                timer1.Stop();
                timer2.Stop();
                timer3.Stop();
                player.Left += x;
                player.Top += y;
            }

            if (e.KeyCode == Keys.F1)
            {
                timer1.Start();
                timer2.Start();
                timer3.Start();
                player.Left += x;
                player.Top += y;
            }

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            player.Left += x;
            player.Top += y;
            
            foreach (Control item in this.Controls)
            {
                if (item is Button && item != player)
                {
                    if (player.Bounds.IntersectsWith(item.Bounds))
                    {
                        this.Controls.Remove(item);
                        score++;
                        boyut1 += 5;
                        label1.Text = "Puan:" + score;
                        player.Size = new Size(boyut1, boyut1);
                        player.Text = boyut1.ToString();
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
                        score += 2;
                        boyut1 += 10;
                        label1.Text = "Puan:" + score;
                        player.Size = new Size(boyut1, boyut1);
                        player.Text = boyut1.ToString();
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
                        score += 1;
                        boyut1 += 5;
                        label1.Text = "Puan:" + score;
                        player.Size = new Size(boyut1, boyut1);
                        player.Text = boyut1.ToString();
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
                        score += 1;
                        boyut1 += 5;
                        label1.Text = "Puan:" + score;
                        player.Size = new Size(boyut1, boyut1);
                        player.Text = boyut1.ToString();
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
                        score += 1;
                        boyut1 += 5;
                        label1.Text = "Puan:" + score;
                        player.Size = new Size(boyut1, boyut1);
                        player.Text = boyut1.ToString();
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
                        score += 1;
                        boyut1 += 5;
                        label1.Text = "Puan:" + score;
                        player.Size = new Size(boyut1, boyut1);
                        player.Text = boyut1.ToString();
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
                        score += 1;
                        boyut1 += 5;
                        label1.Text = "Puan:" + score;
                        player.Size = new Size(boyut1, boyut1);
                        player.Text = boyut1.ToString();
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
                        score += 1;
                        boyut1 += 5;
                        label1.Text = "Puan:" + score;
                        player.Size = new Size(boyut1, boyut1);
                        player.Text = boyut1.ToString();
                        break;
                    }
                }
            }

            if (boyut1 >= 500)
            {
                boyut1 = 70;
                score = 0;
                Form4 frm4 = new Form4();
                frm4.Show();
                this.Close();
            }
        }

        Button buton = new Button();
        Random yer = new Random();
        Button buton2 = new Button();
        Random yer2 = new Random();
        Button buton3 = new Button();
        Random yer3 = new Random();
        Button buton4 = new Button();
        Random yer4 = new Random();
        Button buton5 = new Button();
        Random yer5 = new Random();
        Button buton6 = new Button();
        Random yer6 = new Random();
        Button buton7 = new Button();
        Random yer7 = new Random();
        Button buton8 = new Button();
        Random yer8 = new Random();

        private void timer2_Tick(object sender, EventArgs e)
        {
            buton.Size = new Size(35, 35);
            buton.BackColor = Color.Red;
            buton.Location = new Point(
                yer.Next(this.ClientSize.Width - 15),
                yer.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton);

            buton3.Size = new Size(35, 35);
            buton3.BackColor = Color.Green;
            buton3.Location = new Point(
                yer3.Next(this.ClientSize.Width - 15),
                yer3.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton3);

            buton4.Size = new Size(35, 35);
            buton4.BackColor = Color.LightBlue;
            buton4.Location = new Point(
                yer4.Next(this.ClientSize.Width - 15),
                yer4.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton4);

            buton5.Size = new Size(35, 35);
            buton5.BackColor = Color.Lime;
            buton5.Location = new Point(
                yer5.Next(this.ClientSize.Width - 15),
                yer5.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton5);

            buton6.Size = new Size(35, 35);
            buton6.BackColor = Color.Yellow;
            buton6.Location = new Point(
                yer6.Next(this.ClientSize.Width - 15),
                yer6.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton6);
            buton7.Size = new Size(35, 35);
            buton7.BackColor = Color.Orange;
            buton7.Location = new Point(
                yer7.Next(this.ClientSize.Width - 15),
                yer7.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton7);

            buton8.Size = new Size(35, 35);
            buton8.BackColor = Color.DarkOrange;
            buton8.Location = new Point(
                yer8.Next(this.ClientSize.Width - 15),
                yer8.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton8);
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            buton2.Size = new Size(35, 35);
            buton2.BackColor = Color.DarkSlateBlue;
            buton2.Location = new Point(
                yer2.Next(this.ClientSize.Width - 15),
                yer2.Next(this.ClientSize.Height - 15));

            this.Controls.Add(buton2);
        }
    }
}
