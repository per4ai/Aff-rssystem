namespace Affärssystem
{
    partial class Kassa
    {
        
        private System.ComponentModel.IContainer components = null;
       
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void GetV()
        {
            button3.Click += buttonPrintReceipt_Click;
        }

        private Button buttonAddToRefund;

        private void InitializeComponent()
        {
            label1 = new Label();
            button6 = new Button();
            button1 = new Button();
            button2 = new Button();
            label3 = new Label();
            label4 = new Label();
            dataGridViewProducts = new DataGridView();
            buttonAddToPurchase = new Button();
            dataGridViewTrolley = new DataGridView();
            label5 = new Label();
            button3 = new Button();
            button5 = new Button();
            receiptTextBox = new TextBox();
            refundButton = new Button();
            button7 = new Button();
            // button4 = new Button();
            // buttonAddToPurchase = new System.Windows.Forms.Button();
            // buttonAddToRefund = new System.Windows.Forms.Button();

            buttonAddToRefund = new Button(); // Ensure buttonAddToRefund is initialized
            Controls.Add(buttonAddToRefund);

            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTrolley).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            label1.ForeColor = Color.CornflowerBlue;
            label1.Location = new Point(386, 70);
            label1.Name = "label1";
            label1.Size = new Size(257, 21);
            label1.TabIndex = 0;
            label1.Text = "---------Aktuella Kundkorg---------";
            // 
            // button6
            // 
            button6.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button6.BackColor = Color.Bisque;
            button6.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button6.ForeColor = SystemColors.ControlDarkDark;
            button6.Location = new Point(752, 695);
            button6.Margin = new Padding(4, 3, 4, 3);
            button6.Name = "button6";
            button6.Size = new Size(247, 60);
            button6.TabIndex = 46;
            button6.Text = "<< Stänger Kassa<<";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button1.BackColor = Color.Orange;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            button1.ForeColor = SystemColors.ControlDarkDark;
            button1.Location = new Point(859, 317);
            button1.Margin = new Padding(4, 3, 4, 3);
            button1.Name = "button1";
            button1.Size = new Size(129, 119);
            button1.TabIndex = 47;
            button1.Text = "Dagens Försäljning !";
            button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Right;
            button2.BackColor = Color.LightGreen;
            button2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button2.ForeColor = SystemColors.ControlDarkDark;
            button2.Location = new Point(850, 101);
            button2.Margin = new Padding(4, 3, 4, 3);
            button2.Name = "button2";
            button2.Size = new Size(149, 190);
            button2.TabIndex = 48;
            button2.Text = "Ett Kundköp!";
            button2.UseVisualStyleBackColor = false;
            button2.Click += buttonProcessPurchase_Click;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Black", 24F, FontStyle.Bold | FontStyle.Italic | FontStyle.Underline);
            label3.ForeColor = Color.RoyalBlue;
            label3.Location = new Point(12, 9);
            label3.Name = "label3";
            label3.Size = new Size(976, 45);
            label3.TabIndex = 52;
            label3.Text = "                                                                                        K a s s a    ";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            label4.ForeColor = Color.CornflowerBlue;
            label4.Location = new Point(658, 70);
            label4.Name = "label4";
            label4.Size = new Size(180, 21);
            label4.TabIndex = 55;
            label4.Text = "------Köpets Kvitto------";
            // 
            // dataGridViewProducts
            // 
            dataGridViewProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewProducts.BackgroundColor = SystemColors.MenuHighlight;
            dataGridViewProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProducts.Location = new Point(1, 101);
            dataGridViewProducts.Name = "dataGridViewProducts";
            dataGridViewProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewProducts.Size = new Size(369, 654);
            dataGridViewProducts.TabIndex = 56;
            // 
            // buttonAddToPurchase
            // 
            // buttonAddToPurchase
            buttonAddToPurchase.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonAddToPurchase.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            buttonAddToPurchase.ForeColor = SystemColors.ControlDarkDark;
            buttonAddToPurchase.Location = new Point(383, 662);
            buttonAddToPurchase.Name = "buttonAddToPurchase";
            buttonAddToPurchase.Size = new Size(195, 93);
            buttonAddToPurchase.TabIndex = 57;
            buttonAddToPurchase.Text = "Lägg i Kundköp";
            buttonAddToPurchase.UseVisualStyleBackColor = true;
            this.buttonAddToPurchase.Click += new System.EventHandler(this.buttonAddToPurchase_Click);

            // 
            // dataGridViewTrolley
            // 
            dataGridViewTrolley.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dataGridViewTrolley.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewTrolley.BackgroundColor = SystemColors.MenuHighlight;
            dataGridViewTrolley.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewTrolley.Location = new Point(383, 101);
            dataGridViewTrolley.Name = "dataGridViewTrolley";
            dataGridViewTrolley.Size = new Size(258, 550);
            dataGridViewTrolley.TabIndex = 58;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            label5.ForeColor = Color.CornflowerBlue;
            label5.Location = new Point(0, 70);
            label5.Name = "label5";
            label5.Size = new Size(372, 21);
            label5.TabIndex = 59;
            label5.Text = "------------------Aktuella Produkter-------------------";
            // 
            // button3
            // 
            button3.Location = new Point(859, 238);
            button3.Name = "button3";
            button3.Size = new Size(129, 43);
            button3.TabIndex = 60;
            button3.Text = "Kvittoutskift";
            button3.UseVisualStyleBackColor = true;
            button3.Click += buttonPrintReceipt_Click;
            // 
            // button5
            // 
            button5.Location = new Point(859, 517);
            button5.Name = "button5";
            button5.Size = new Size(129, 44);
            button5.TabIndex = 61;
            button5.Text = "PDF";
            button5.UseVisualStyleBackColor = true;
            button5.Click += buttonSaveAsPdf_Click;
            // 
            // receiptTextBox
            // 
            receiptTextBox.Font = new Font("Segoe UI", 7F);
            receiptTextBox.Location = new Point(655, 101);
            receiptTextBox.Multiline = true;
            receiptTextBox.Name = "receiptTextBox";
            receiptTextBox.Size = new Size(183, 550);
            receiptTextBox.TabIndex = 62;
            receiptTextBox.WordWrap = false;
            // 
            // refundButton
            // 
            refundButton.BackColor = Color.Gold;
            refundButton.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            refundButton.ForeColor = SystemColors.ControlDarkDark;
            refundButton.Location = new Point(859, 455);
            refundButton.Name = "refundButton";
            refundButton.Size = new Size(129, 47);
            refundButton.TabIndex = 63;
            refundButton.Text = "Återköp";
            refundButton.UseVisualStyleBackColor = false;
            refundButton.Click += buttonRefund_Click;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.InactiveCaption;
            button7.Location = new Point(859, 618);
            button7.Name = "button7";
            button7.Size = new Size(129, 37);
            button7.TabIndex = 64;
            button7.Text = " << Klarera kvitto";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button4
            //

            // buttonAddToRefund
            buttonAddToRefund.Location = new Point(584, 662);
            buttonAddToRefund.Name = "buttonAddToRefund";
            buttonAddToRefund.Size = new Size(57, 93);
            buttonAddToRefund.TabIndex = 65;
            buttonAddToRefund.Text = "Lägg till Återköp";
            buttonAddToRefund.UseVisualStyleBackColor = true;
            this.buttonAddToRefund.Click += new System.EventHandler(this.buttonAddToRefund_Click);


            // 
            // Kassa
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = SystemColors.GradientActiveCaption;
            ClientSize = new Size(1000, 757);
            //Controls.Add(button4);
            Controls.Add(button7);
            Controls.Add(refundButton);
            Controls.Add(receiptTextBox);
            Controls.Add(button5);
            Controls.Add(button3);
            Controls.Add(label5);
            Controls.Add(dataGridViewTrolley);
            Controls.Add(buttonAddToPurchase);
            Controls.Add(dataGridViewProducts);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(button6);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Kassa";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kassa";
            ((System.ComponentModel.ISupportInitialize)dataGridViewProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewTrolley).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        // #endregion // End of designer generated code

        private Label label1;
        private Button button6;
        private Button button1;
        private Button button2;
        private Label label3;
        private Label label4;
        private DataGridView dataGridViewProducts;
        private Button buttonAddToPurchase;
        private DataGridView dataGridViewTrolley;
        private Label label5;
        private Button button3;
        private Button button5;
        private TextBox receiptTextBox;
        private Button refundButton;
        private Button button7;
        //private Button button4;
    }
}