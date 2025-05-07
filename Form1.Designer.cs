namespace Affärssystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button buttonLoadFile;
        private System.Windows.Forms.Button buttonOpenKassa;
        private System.Windows.Forms.Button buttonOpenLager;
        private System.Windows.Forms.TextBox textBox2;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            buttonLoadFile = new Button();
            buttonOpenKassa = new Button();
            buttonOpenLager = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            textBox3 = new TextBox();
            label3 = new Label();
            button1 = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button2 = new Button();
            label7 = new Label();
            label8 = new Label();
            SuspendLayout();
            // 
            // buttonLoadFile
            // 
            buttonLoadFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            buttonLoadFile.ForeColor = SystemColors.ControlDarkDark;
            buttonLoadFile.Location = new Point(208, 426);
            buttonLoadFile.Margin = new Padding(4, 3, 4, 3);
            buttonLoadFile.Name = "buttonLoadFile";
            buttonLoadFile.Size = new Size(94, 35);
            buttonLoadFile.TabIndex = 0;
            buttonLoadFile.Text = "Ladda CSV DB";
            buttonLoadFile.UseVisualStyleBackColor = true;
            buttonLoadFile.Click += buttonLoadFile_Click;
            // 
            // buttonOpenKassa
            // 
            buttonOpenKassa.BackColor = SystemColors.MenuHighlight;
            buttonOpenKassa.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonOpenKassa.ForeColor = SystemColors.ButtonHighlight;
            buttonOpenKassa.Location = new Point(13, 159);
            buttonOpenKassa.Margin = new Padding(4, 3, 4, 3);
            buttonOpenKassa.Name = "buttonOpenKassa";
            buttonOpenKassa.Size = new Size(188, 54);
            buttonOpenKassa.TabIndex = 1;
            buttonOpenKassa.Text = "Öppna Kassa";
            buttonOpenKassa.UseVisualStyleBackColor = false;
            buttonOpenKassa.Click += buttonOpenKassa_Click;
            // 
            // buttonOpenLager
            // 
            buttonOpenLager.BackColor = SystemColors.MenuHighlight;
            buttonOpenLager.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            buttonOpenLager.ForeColor = SystemColors.ButtonHighlight;
            buttonOpenLager.Location = new Point(13, 223);
            buttonOpenLager.Margin = new Padding(4, 3, 4, 3);
            buttonOpenLager.Name = "buttonOpenLager";
            buttonOpenLager.Size = new Size(188, 54);
            buttonOpenLager.TabIndex = 2;
            buttonOpenLager.Text = "Öppna Lager";
            buttonOpenLager.UseVisualStyleBackColor = false;
            buttonOpenLager.Click += buttonOpenLager_Click;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox2.Location = new Point(312, 206);
            textBox2.Margin = new Padding(4, 3, 4, 3);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(321, 114);
            textBox2.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox1.Location = new Point(312, 341);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(321, 160);
            textBox1.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(316, 323);
            label1.Name = "label1";
            label1.Size = new Size(49, 15);
            label1.TabIndex = 5;
            label1.Text = "Nyheter";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label2.ForeColor = SystemColors.ControlDarkDark;
            label2.Location = new Point(316, 188);
            label2.Name = "label2";
            label2.Size = new Size(46, 15);
            label2.TabIndex = 6;
            label2.Text = "Viktigt!";
            // 
            // textBox3
            // 
            textBox3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            textBox3.Location = new Point(312, 162);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(321, 23);
            textBox3.TabIndex = 7;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(316, 144);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 8;
            label3.Text = "- Prio -";
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.BackColor = SystemColors.ActiveBorder;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(12, 465);
            button1.Name = "button1";
            button1.Size = new Size(189, 36);
            button1.TabIndex = 9;
            button1.Text = "Avsluta System";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(0, 0);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline);
            label5.ForeColor = SystemColors.ControlDarkDark;
            label5.Location = new Point(12, 122);
            label5.Name = "label5";
            label5.Size = new Size(187, 25);
            label5.TabIndex = 11;
            label5.Text = "    -- Dagens Vy --    ";
            label5.Click += label5_Click_1;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.BackColor = Color.SandyBrown;
            label6.BorderStyle = BorderStyle.Fixed3D;
            label6.Font = new Font("Segoe UI Black", 24F, FontStyle.Italic | FontStyle.Underline);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(7, 9);
            label6.Name = "label6";
            label6.Size = new Size(632, 47);
            label6.TabIndex = 12;
            label6.Text = "               - Affärssystemet för alla - V2  ";
            label6.Click += label6_Click;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button2.ForeColor = SystemColors.ControlDarkDark;
            button2.Location = new Point(208, 465);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(94, 35);
            button2.TabIndex = 13;
            button2.Text = "Spara CSV DB";
            button2.UseVisualStyleBackColor = true;
            button2.Click += SaveCSVFile_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(745, 116);
            label7.Name = "label7";
            label7.Size = new Size(0, 15);
            label7.TabIndex = 14;
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 14F, FontStyle.Bold | FontStyle.Italic);
            label8.ForeColor = SystemColors.ControlDarkDark;
            label8.Location = new Point(347, 71);
            label8.Name = "label8";
            label8.Size = new Size(286, 25);
            label8.TabIndex = 15;
            label8.Text = "-- Nyheter för medarbetaren --";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Bisque;
            ClientSize = new Size(645, 512);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(button2);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(textBox3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox1);
            Controls.Add(textBox2);
            Controls.Add(buttonOpenLager);
            Controls.Add(buttonOpenKassa);
            Controls.Add(buttonLoadFile);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Affärssystem";
            ResumeLayout(false);
            PerformLayout();
        }
        private TextBox textBox1;
        private Label label1;
        private Label label2;
        private TextBox textBox3;
        private Label label3;
        private Button button1;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button2;
        private Label label7;
        private Label label8;
    }
}
