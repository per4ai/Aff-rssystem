namespace Affärssystem
{
    partial class Lager
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonLoadFile;
        private System.Windows.Forms.TextBox textBox1;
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
            dataGridView1 = new DataGridView();
            buttonLoadFile = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            FirstLineTextBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            Firstline = new Label();
            FirstLineTextBox2 = new TextBox();
            label3 = new Label();
            comboBoxCategory = new ComboBox();
            label4 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            textBox9 = new TextBox();
            textBox10 = new TextBox();
            textBox11 = new TextBox();
            textBox13 = new TextBox();
            label15 = new Label();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            label16 = new Label();
            searchTextBox = new TextBox();
            comboBox1 = new ComboBox();
            label17 = new Label();
            label18 = new Label();
            textBox12 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.MenuHighlight;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(14, 46);
            dataGridView1.Margin = new Padding(4, 3, 4, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(905, 445);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridview1_CellContentClick;
            // 
            // buttonLoadFile
            // 
            buttonLoadFile.Location = new Point(14, 702);
            buttonLoadFile.Margin = new Padding(4, 3, 4, 3);
            buttonLoadFile.Name = "buttonLoadFile";
            buttonLoadFile.Size = new Size(113, 27);
            buttonLoadFile.TabIndex = 1;
            buttonLoadFile.Text = "Ladda CSV DB";
            buttonLoadFile.UseVisualStyleBackColor = true;
            buttonLoadFile.Click += buttonLoadFile_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(422, 593);
            textBox1.Margin = new Padding(4, 3, 4, 3);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(162, 23);
            textBox1.TabIndex = 2;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(422, 637);
            textBox2.Margin = new Padding(4, 3, 4, 3);
            textBox2.Multiline = true;
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(161, 23);
            textBox2.TabIndex = 3;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(422, 682);
            textBox3.Multiline = true;
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(163, 23);
            textBox3.TabIndex = 4;
            // 
            // FirstLineTextBox
            // 
            FirstLineTextBox.Location = new Point(17, 632);
            FirstLineTextBox.Multiline = true;
            FirstLineTextBox.Name = "FirstLineTextBox";
            FirstLineTextBox.Size = new Size(115, 23);
            FirstLineTextBox.TabIndex = 5;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(152, 614);
            label1.Name = "label1";
            label1.Size = new Size(121, 15);
            label1.TabIndex = 6;
            label1.Text = "Användarinstruktion";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label2.Location = new Point(152, 574);
            label2.Name = "label2";
            label2.Size = new Size(0, 15);
            label2.TabIndex = 7;
            // 
            // Firstline
            // 
            Firstline.AutoSize = true;
            Firstline.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Firstline.ForeColor = SystemColors.ControlDarkDark;
            Firstline.Location = new Point(17, 616);
            Firstline.Name = "Firstline";
            Firstline.Size = new Size(96, 15);
            Firstline.TabIndex = 8;
            Firstline.Text = "Firstlinetextbox";
            Firstline.Visible = false;
            // 
            // FirstLineTextBox2
            // 
            FirstLineTextBox2.Location = new Point(17, 674);
            FirstLineTextBox2.Multiline = true;
            FirstLineTextBox2.Name = "FirstLineTextBox2";
            FirstLineTextBox2.Size = new Size(115, 23);
            FirstLineTextBox2.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(17, 658);
            label3.Name = "label3";
            label3.Size = new Size(108, 15);
            label3.TabIndex = 10;
            label3.Text = "FirstLineTextBox2";
            label3.Visible = false;
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(795, 528);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(126, 23);
            comboBoxCategory.Sorted = true;
            comboBoxCategory.TabIndex = 1;
            comboBoxCategory.SelectedIndexChanged += comboBoxCategory_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label4.ForeColor = SystemColors.ControlDarkDark;
            label4.Location = new Point(795, 509);
            label4.Name = "label4";
            label4.Size = new Size(80, 15);
            label4.TabIndex = 12;
            label4.Text = "Vald kategori";
            // 
            // button1
            // 
            button1.BackColor = Color.DarkKhaki;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.ForeColor = SystemColors.ControlDarkDark;
            button1.Location = new Point(795, 652);
            button1.Name = "button1";
            button1.Size = new Size(126, 25);
            button1.TabIndex = 14;
            button1.Text = "+ Lägg till produkt +";
            button1.UseVisualStyleBackColor = false;
            button1.Click += buttonAddProduct_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Tomato;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = SystemColors.ControlDarkDark;
            button2.Location = new Point(795, 681);
            button2.Name = "button2";
            button2.Size = new Size(126, 25);
            button2.TabIndex = 15;
            button2.Text = "- Ta bort produkt -";
            button2.UseVisualStyleBackColor = false;
            button2.Click += buttonDeleteProduct_Click;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 12F);
            button3.ForeColor = SystemColors.ControlDarkDark;
            button3.Location = new Point(17, 557);
            button3.Name = "button3";
            button3.Size = new Size(115, 56);
            button3.TabIndex = 17;
            button3.Text = "Leverans - Påfyll";
            button3.UseVisualStyleBackColor = true;
            button3.Click += buttonLeverance_Click;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(422, 726);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(163, 23);
            textBox4.TabIndex = 5;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(609, 592);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(163, 23);
            textBox5.TabIndex = 7;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(608, 636);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(163, 23);
            textBox6.TabIndex = 8;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(611, 681);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(163, 23);
            textBox7.TabIndex = 9;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(611, 724);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(163, 23);
            textBox8.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label5.ForeColor = SystemColors.HotTrack;
            label5.Location = new Point(422, 576);
            label5.Name = "label5";
            label5.Size = new Size(18, 15);
            label5.TabIndex = 26;
            label5.Text = "Id";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label6.ForeColor = SystemColors.HotTrack;
            label6.Location = new Point(422, 620);
            label6.Name = "label6";
            label6.Size = new Size(40, 15);
            label6.TabIndex = 27;
            label6.Text = "Namn";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label7.ForeColor = SystemColors.HotTrack;
            label7.Location = new Point(422, 664);
            label7.Name = "label7";
            label7.Size = new Size(27, 15);
            label7.TabIndex = 28;
            label7.Text = "Pris";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label8.ForeColor = SystemColors.HotTrack;
            label8.Location = new Point(422, 708);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 29;
            label8.Text = "Kategori";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label9.ForeColor = SystemColors.HotTrack;
            label9.Location = new Point(611, 576);
            label9.Name = "label9";
            label9.Size = new Size(40, 15);
            label9.TabIndex = 30;
            label9.Text = "Info 1";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label10.ForeColor = SystemColors.ControlDark;
            label10.Location = new Point(611, 750);
            label10.Name = "label10";
            label10.Size = new Size(46, 15);
            label10.TabIndex = 40;
            label10.Text = "Extra 2";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label11.ForeColor = SystemColors.HotTrack;
            label11.Location = new Point(422, 749);
            label11.Name = "label11";
            label11.Size = new Size(51, 15);
            label11.TabIndex = 39;
            label11.Text = "Enheter";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label12.ForeColor = SystemColors.HotTrack;
            label12.Location = new Point(611, 708);
            label12.Name = "label12";
            label12.Size = new Size(40, 15);
            label12.TabIndex = 38;
            label12.Text = "Info 4";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label13.ForeColor = SystemColors.HotTrack;
            label13.Location = new Point(610, 665);
            label13.Name = "label13";
            label13.Size = new Size(40, 15);
            label13.TabIndex = 37;
            label13.Text = "Info 3";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label14.ForeColor = SystemColors.HotTrack;
            label14.Location = new Point(610, 619);
            label14.Name = "label14";
            label14.Size = new Size(40, 15);
            label14.TabIndex = 36;
            label14.Text = "Info 2";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(422, 766);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(163, 23);
            textBox9.TabIndex = 6;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(611, 766);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(163, 23);
            textBox10.TabIndex = 11;
            // 
            // textBox11
            // 
            textBox11.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            textBox11.ForeColor = Color.Maroon;
            textBox11.Location = new Point(152, 632);
            textBox11.Multiline = true;
            textBox11.Name = "textBox11";
            textBox11.ScrollBars = ScrollBars.Vertical;
            textBox11.Size = new Size(253, 128);
            textBox11.TabIndex = 33;
            // 
            // textBox13
            // 
            textBox13.Location = new Point(14, 766);
            textBox13.Name = "textBox13";
            textBox13.Size = new Size(391, 23);
            textBox13.TabIndex = 20;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline);
            label15.ForeColor = SystemColors.HotTrack;
            label15.Location = new Point(422, 539);
            label15.Name = "label15";
            label15.Size = new Size(352, 32);
            label15.TabIndex = 41;
            label15.Text = "            Aktuell Produkt           ";
            // 
            // button4
            // 
            button4.Location = new Point(14, 733);
            button4.Margin = new Padding(4, 3, 4, 3);
            button4.Name = "button4";
            button4.Size = new Size(113, 27);
            button4.TabIndex = 43;
            button4.Text = "Spara CSV DB";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button5.ForeColor = SystemColors.ControlDarkDark;
            button5.Location = new Point(795, 590);
            button5.Name = "button5";
            button5.Size = new Size(126, 25);
            button5.TabIndex = 13;
            button5.Text = "Alla Produkter";
            button5.UseVisualStyleBackColor = true;
            button5.Click += ButtonAddAllProducts_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Bisque;
            button6.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button6.ForeColor = SystemColors.ControlDarkDark;
            button6.Location = new Point(795, 766);
            button6.Margin = new Padding(4, 3, 4, 3);
            button6.Name = "button6";
            button6.Size = new Size(126, 25);
            button6.TabIndex = 16;
            button6.Text = "<< Stäng Lager <<";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button7.ForeColor = SystemColors.ControlDarkDark;
            button7.Location = new Point(795, 621);
            button7.Name = "button7";
            button7.Size = new Size(126, 25);
            button7.TabIndex = 12;
            button7.Text = "Produktdetaljer ?";
            button7.UseVisualStyleBackColor = true;
            button7.Click += selectedProductDetails_Click;
            // 
            // button8
            // 
            button8.ForeColor = SystemColors.ControlDarkDark;
            button8.Location = new Point(14, 704);
            button8.Margin = new Padding(4, 3, 4, 3);
            button8.Name = "button8";
            button8.Size = new Size(118, 27);
            button8.TabIndex = 18;
            button8.Text = "Ladda CSV DB";
            button8.UseVisualStyleBackColor = true;
            button8.Click += buttonLoadFile_Click;
            // 
            // button9
            // 
            button9.ForeColor = SystemColors.ControlDarkDark;
            button9.Location = new Point(14, 735);
            button9.Margin = new Padding(4, 3, 4, 3);
            button9.Name = "button9";
            button9.Size = new Size(118, 27);
            button9.TabIndex = 19;
            button9.Text = "Spara CSV DB";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.FlatStyle = FlatStyle.Flat;
            label16.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline, GraphicsUnit.Point, 0);
            label16.ForeColor = SystemColors.HotTrack;
            label16.Location = new Point(10, -2);
            label16.Name = "label16";
            label16.Size = new Size(909, 45);
            label16.TabIndex = 44;
            label16.Text = "                                                                                L a g e r     ";
            // 
            // searchTextBox
            // 
            searchTextBox.Location = new Point(17, 528);
            searchTextBox.Name = "searchTextBox";
            searchTextBox.Size = new Size(251, 23);
            searchTextBox.TabIndex = 45;
            searchTextBox.TextChanged += textBoxSearch_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(284, 528);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 46;
            comboBox1.SelectedIndexChanged += comboBoxCategory_SelectedSearchIndexChanged;
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label17.ForeColor = SystemColors.ControlDarkDark;
            label17.Location = new Point(17, 509);
            label17.Name = "label17";
            label17.Size = new Size(47, 15);
            label17.TabIndex = 47;
            label17.Text = "Sökfält";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label18.ForeColor = SystemColors.ControlDarkDark;
            label18.Location = new Point(284, 509);
            label18.Name = "label18";
            label18.Size = new Size(71, 15);
            label18.TabIndex = 48;
            label18.Text = "Sökattribut";
            label18.Click += label18_Click;
            // 
            // textBox12
            // 
            textBox12.Location = new Point(152, 588);
            textBox12.Name = "textBox12";
            textBox12.Size = new Size(253, 23);
            textBox12.TabIndex = 49;
            // 
            // Lager
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(933, 801);
            Controls.Add(textBox12);
            Controls.Add(label18);
            Controls.Add(label17);
            Controls.Add(comboBox1);
            Controls.Add(searchTextBox);
            Controls.Add(label16);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button9);
            Controls.Add(button4);
            Controls.Add(label15);
            Controls.Add(label10);
            Controls.Add(label11);
            Controls.Add(label12);
            Controls.Add(label13);
            Controls.Add(label14);
            Controls.Add(textBox9);
            Controls.Add(textBox10);
            Controls.Add(textBox11);
            Controls.Add(textBox13);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(textBox8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label4);
            Controls.Add(comboBoxCategory);
            Controls.Add(label3);
            Controls.Add(FirstLineTextBox2);
            Controls.Add(Firstline);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(FirstLineTextBox);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(button8);
            Controls.Add(textBox1);
            Controls.Add(buttonLoadFile);
            Controls.Add(dataGridView1);
            Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "Lager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " Lager  ";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private TextBox textBox3;
        private TextBox FirstLineTextBox;
        private Label label1;
        private Label label2;
        private Label Firstline;
        private TextBox FirstLineTextBox2;
        private Label label3;
        private ComboBox comboBoxCategory;
        private Label label4;
        private Button button1;
        private Button button2;
        private Button button3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private TextBox textBox9;
        private TextBox textBox10;
        private TextBox textBox11;
        private TextBox textBox13;
        private Label label15;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Label label16;
        private TextBox searchTextBox;
        private ComboBox comboBox1;
        private Label label17;
        private Label label18;
        private TextBox textBox12;
    }
}
