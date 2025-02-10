namespace NEA1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            rtbTest = new RichTextBox();
            label1 = new Label();
            PriceButton = new Button();
            PerChangeButton = new Button();
            TimeButton = new Button();
            txtStockName = new TextBox();
            comboBox1 = new ComboBox();
            button1 = new Button();
            btnInterogateD = new Button();
            btnDailyPriceChange = new Button();
            SuspendLayout();
            // 
            // rtbTest
            // 
            rtbTest.Location = new Point(12, 12);
            rtbTest.Name = "rtbTest";
            rtbTest.Size = new Size(762, 244);
            rtbTest.TabIndex = 0;
            rtbTest.Text = "";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(35, 274);
            label1.Name = "label1";
            label1.Size = new Size(110, 15);
            label1.TabIndex = 1;
            label1.Text = "enter a stock name ";
            // 
            // PriceButton
            // 
            PriceButton.Location = new Point(375, 280);
            PriceButton.Name = "PriceButton";
            PriceButton.Size = new Size(143, 37);
            PriceButton.TabIndex = 2;
            PriceButton.Text = "Price";
            PriceButton.UseVisualStyleBackColor = true;
            PriceButton.Click += PriceButton_Click;
            // 
            // PerChangeButton
            // 
            PerChangeButton.Location = new Point(375, 325);
            PerChangeButton.Name = "PerChangeButton";
            PerChangeButton.Size = new Size(143, 37);
            PerChangeButton.TabIndex = 3;
            PerChangeButton.Text = "%change";
            PerChangeButton.UseVisualStyleBackColor = true;
            // 
            // TimeButton
            // 
            TimeButton.Location = new Point(375, 368);
            TimeButton.Name = "TimeButton";
            TimeButton.Size = new Size(143, 37);
            TimeButton.TabIndex = 4;
            TimeButton.Text = "Time updated";
            TimeButton.UseVisualStyleBackColor = true;
            // 
            // txtStockName
            // 
            txtStockName.Location = new Point(35, 308);
            txtStockName.Name = "txtStockName";
            txtStockName.Size = new Size(100, 23);
            txtStockName.TabIndex = 5;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "apple ", "microsoft" });
            comboBox1.Location = new Point(165, 308);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 6;
            // 
            // button1
            // 
            button1.Location = new Point(670, 304);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 7;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnInterogateD
            // 
            btnInterogateD.Location = new Point(670, 348);
            btnInterogateD.Name = "btnInterogateD";
            btnInterogateD.Size = new Size(75, 23);
            btnInterogateD.TabIndex = 8;
            btnInterogateD.Text = "button2";
            btnInterogateD.UseVisualStyleBackColor = true;
            btnInterogateD.Click += btnInterogateD_Click;
            // 
            // btnDailyPriceChange
            // 
            btnDailyPriceChange.Location = new Point(12, 409);
            btnDailyPriceChange.Name = "btnDailyPriceChange";
            btnDailyPriceChange.Size = new Size(114, 29);
            btnDailyPriceChange.TabIndex = 9;
            btnDailyPriceChange.Text = "Daily Price Change";
            btnDailyPriceChange.UseVisualStyleBackColor = true;
            btnDailyPriceChange.Click += btnDailyPriceChange_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDailyPriceChange);
            Controls.Add(btnInterogateD);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Controls.Add(txtStockName);
            Controls.Add(TimeButton);
            Controls.Add(PerChangeButton);
            Controls.Add(PriceButton);
            Controls.Add(label1);
            Controls.Add(rtbTest);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbTest;
        private Label label1;
        private Button PriceButton;
        private Button PerChangeButton;
        private Button TimeButton;
        private TextBox txtStockName;
        private ComboBox comboBox1;
        private Button button1;
        private Button btnInterogateD;
        private Button btnDailyPriceChange;
    }
}