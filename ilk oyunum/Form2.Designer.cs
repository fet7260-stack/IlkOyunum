namespace ilk_oyunum_
{
    partial class Form2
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
            button1 = new Button();
            button2 = new Button();
            label1 = new Label();
            button3 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(-8, -6);
            button1.Name = "button1";
            button1.Size = new Size(816, 606);
            button1.TabIndex = 0;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI Variable Small", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button2.Location = new Point(295, 295);
            button2.Name = "button2";
            button2.Size = new Size(200, 69);
            button2.TabIndex = 1;
            button2.Text = "TEK KİŞİLİK";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.ForestGreen;
            label1.Font = new Font("Segoe UI Variable Small", 48F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.Location = new Point(142, 139);
            label1.Name = "label1";
            label1.Size = new Size(505, 106);
            label1.TabIndex = 3;
            label1.Text = "İlk agar.iom";
            // 
            // button3
            // 
            button3.BackColor = Color.Red;
            button3.Font = new Font("Segoe UI Variable Small", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button3.Location = new Point(295, 433);
            button3.Name = "button3";
            button3.Size = new Size(200, 69);
            button3.TabIndex = 4;
            button3.Text = "2 KİŞİLİK";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 594);
            Controls.Add(button3);
            Controls.Add(label1);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "Form2";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Label label1;
        private Button button3;
    }
}