namespace ilk_oyunum_
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            timer1 = new System.Windows.Forms.Timer(components);
            player = new PictureBox();
            player2 = new PictureBox();
            timer2 = new System.Windows.Forms.Timer(components);
            canbar1 = new ProgressBar();
            canbar2 = new ProgressBar();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            timer3 = new System.Windows.Forms.Timer(components);
            timer4 = new System.Windows.Forms.Timer(components);
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            timer5 = new System.Windows.Forms.Timer(components);
            timer6 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)player).BeginInit();
            ((System.ComponentModel.ISupportInitialize)player2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 10;
            timer1.Tick += timer1_Tick;
            // 
            // player
            // 
            player.Location = new Point(298, 267);
            player.Name = "player";
            player.Size = new Size(133, 113);
            player.SizeMode = PictureBoxSizeMode.Zoom;
            player.TabIndex = 6;
            player.TabStop = false;
            player.Click += player_Click_1;
            player.PreviewKeyDown += player_KeyDown;
            // 
            // player2
            // 
            player2.Location = new Point(805, 267);
            player2.Name = "player2";
            player2.Size = new Size(133, 113);
            player2.SizeMode = PictureBoxSizeMode.Zoom;
            player2.TabIndex = 7;
            player2.TabStop = false;
            player2.Click += player2_Click;
            player2.PreviewKeyDown += player2_PreviewKeyDown;
            // 
            // timer2
            // 
            timer2.Enabled = true;
            timer2.Interval = 3000;
            timer2.Tick += timer2_Tick;
            // 
            // canbar1
            // 
            canbar1.Location = new Point(12, 32);
            canbar1.Name = "canbar1";
            canbar1.Size = new Size(287, 35);
            canbar1.TabIndex = 8;
            canbar1.Click += progressBar1_Click;
            // 
            // canbar2
            // 
            canbar2.Location = new Point(941, 32);
            canbar2.Name = "canbar2";
            canbar2.Size = new Size(287, 35);
            canbar2.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Variable Small", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(12, 5);
            label1.Name = "label1";
            label1.Size = new Size(169, 24);
            label1.TabIndex = 10;
            label1.Text = "1.Oyuncu'nun Canı";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Variable Small", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label2.Location = new Point(1059, 5);
            label2.Name = "label2";
            label2.Size = new Size(171, 24);
            label2.TabIndex = 11;
            label2.Text = "2.Oyuncu'nun Canı";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Highlight;
            textBox1.Location = new Point(273, 237);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(158, 143);
            textBox1.TabIndex = 12;
            textBox1.Visible = false;
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.Highlight;
            textBox2.Location = new Point(780, 237);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(158, 143);
            textBox2.TabIndex = 13;
            textBox2.Visible = false;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // timer3
            // 
            timer3.Enabled = true;
            timer3.Interval = 6000;
            timer3.Tick += timer3_Tick;
            // 
            // timer4
            // 
            timer4.Enabled = true;
            timer4.Interval = 5000;
            timer4.Tick += timer4_Tick;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label3.Location = new Point(14, 81);
            label3.Name = "label3";
            label3.Size = new Size(120, 22);
            label3.TabIndex = 14;
            label3.Text = "KONTROLLER";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label4.Location = new Point(1108, 81);
            label4.Name = "label4";
            label4.Size = new Size(120, 22);
            label4.TabIndex = 15;
            label4.Text = "KONTROLLER";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label5.Location = new Point(12, 103);
            label5.Name = "label5";
            label5.Size = new Size(141, 22);
            label5.TabIndex = 16;
            label5.Text = "YÜRÜME: WASD";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label6.Location = new Point(14, 125);
            label6.Name = "label6";
            label6.Size = new Size(81, 22);
            label6.TabIndex = 17;
            label6.Text = "DASH: Q";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label7.Location = new Point(12, 147);
            label7.Name = "label7";
            label7.Size = new Size(94, 22);
            label7.TabIndex = 18;
            label7.Text = "SALDIRI: E";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label8.Location = new Point(14, 169);
            label8.Name = "label8";
            label8.Size = new Size(100, 22);
            label8.TabIndex = 19;
            label8.Text = "KALKAN: R";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label9.Location = new Point(1124, 169);
            label9.Name = "label9";
            label9.Size = new Size(102, 22);
            label9.TabIndex = 23;
            label9.Text = "KALKAN: H";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label10.Location = new Point(1126, 147);
            label10.Name = "label10";
            label10.Size = new Size(98, 22);
            label10.TabIndex = 22;
            label10.Text = "SALDIRI: O";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label11.Location = new Point(1140, 125);
            label11.Name = "label11";
            label11.Size = new Size(80, 22);
            label11.TabIndex = 21;
            label11.Text = "DASH: U";
            label11.Click += label11_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI Variable Small", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label12.Location = new Point(1105, 103);
            label12.Name = "label12";
            label12.Size = new Size(123, 22);
            label12.TabIndex = 20;
            label12.Text = "YÜRÜME: IJKL";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.Diamond_Sword1;
            pictureBox1.Location = new Point(381, 306);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(78, 74);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 24;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.Diamond_Sword1;
            pictureBox2.Location = new Point(885, 306);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(78, 74);
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.TabIndex = 25;
            pictureBox2.TabStop = false;
            // 
            // timer5
            // 
            timer5.Interval = 150;
            timer5.Tick += timer5_Tick;
            // 
            // timer6
            // 
            timer6.Interval = 150;
            timer6.Tick += timer6_Tick;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 694);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(label12);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(canbar2);
            Controls.Add(canbar1);
            Controls.Add(player2);
            Controls.Add(player);
            Controls.Add(textBox1);
            Controls.Add(textBox2);
            Name = "Form3";
            Text = "SALDIRI: E";
            Load += Form3_Load;
            KeyDown += Form3_KeyDown;
            PreviewKeyDown += player_PreviewKeyDown;
            ((System.ComponentModel.ISupportInitialize)player).EndInit();
            ((System.ComponentModel.ISupportInitialize)player2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Timer timer1;
        private PictureBox player;
        private PictureBox player2;
        private System.Windows.Forms.Timer timer2;
        private ProgressBar canbar1;
        private ProgressBar canbar2;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private System.Windows.Forms.Timer timer3;
        private System.Windows.Forms.Timer timer4;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private System.Windows.Forms.Timer timer5;
        private System.Windows.Forms.Timer timer6;
    }
}