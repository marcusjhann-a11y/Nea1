namespace NEA1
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
            panel1 = new Panel();
            TPFButton = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            panel2 = new Panel();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            bindingSource1 = new BindingSource(components);
            bindingSource2 = new BindingSource(components);
            formsPlot1 = new ScottPlot.WinForms.FormsPlot();
            button5 = new Button();
            label7 = new Label();
            button6 = new Button();
            label8 = new Label();
            button4 = new Button();
            label12 = new Label();
            label13 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource2).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(TPFButton);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(191, 498);
            panel1.TabIndex = 0;
            // 
            // TPFButton
            // 
            TPFButton.BackColor = Color.SteelBlue;
            TPFButton.FlatStyle = FlatStyle.Flat;
            TPFButton.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TPFButton.ForeColor = SystemColors.ButtonFace;
            TPFButton.Location = new Point(3, 367);
            TPFButton.Name = "TPFButton";
            TPFButton.Size = new Size(185, 116);
            TPFButton.TabIndex = 3;
            TPFButton.Text = "📈 Top Performing Stocks";
            TPFButton.UseVisualStyleBackColor = false;
            TPFButton.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.SteelBlue;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ButtonFace;
            button3.Location = new Point(3, 247);
            button3.Name = "button3";
            button3.Size = new Size(185, 116);
            button3.TabIndex = 2;
            button3.Text = "🎯 Portfolio Tracker";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.SteelBlue;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button2.ForeColor = SystemColors.ButtonFace;
            button2.Location = new Point(3, 126);
            button2.Name = "button2";
            button2.Size = new Size(185, 116);
            button2.TabIndex = 1;
            button2.Text = "🔎 Search";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DodgerBlue;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 21.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonFace;
            button1.Location = new Point(3, 4);
            button1.Name = "button1";
            button1.Size = new Size(185, 116);
            button1.TabIndex = 0;
            button1.Text = "🏠 Home";
            button1.UseVisualStyleBackColor = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(label11);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(191, 367);
            panel2.Name = "panel2";
            panel2.Size = new Size(745, 131);
            panel2.TabIndex = 1;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ButtonHighlight;
            label11.Location = new Point(159, 91);
            label11.Name = "label11";
            label11.Size = new Size(74, 25);
            label11.TabIndex = 13;
            label11.Text = "change";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ButtonHighlight;
            label10.Location = new Point(159, 56);
            label10.Name = "label10";
            label10.Size = new Size(120, 25);
            label10.TabIndex = 12;
            label10.Text = "Assets Value:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ButtonHighlight;
            label9.Location = new Point(159, 19);
            label9.Name = "label9";
            label9.Size = new Size(139, 25);
            label9.TabIndex = 11;
            label9.Text = "Cash Available:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(474, 88);
            label6.Name = "label6";
            label6.Size = new Size(0, 15);
            label6.TabIndex = 10;
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(6, 88);
            label5.Name = "label5";
            label5.Size = new Size(142, 25);
            label5.TabIndex = 9;
            label5.Text = "24hr % change:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(33, 56);
            label4.Name = "label4";
            label4.Size = new Size(120, 25);
            label4.TabIndex = 8;
            label4.Text = "Assets Value:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 56);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 7;
            label3.Text = "label3";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(14, 19);
            label2.Name = "label2";
            label2.Size = new Size(139, 25);
            label2.TabIndex = 6;
            label2.Text = "Cash Available:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(397, 88);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 0;
            label1.Text = "Logged in as:";
            label1.Click += label1_Click;
            // 
            // formsPlot1
            // 
            formsPlot1.BackColor = Color.SteelBlue;
            formsPlot1.DisplayScale = 1F;
            formsPlot1.Location = new Point(191, 32);
            formsPlot1.Name = "formsPlot1";
            formsPlot1.Size = new Size(501, 234);
            formsPlot1.TabIndex = 2;
            // 
            // button5
            // 
            button5.BackColor = Color.SteelBlue;
            button5.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button5.ForeColor = SystemColors.ButtonHighlight;
            button5.Location = new Point(780, 10);
            button5.Name = "button5";
            button5.Size = new Size(156, 89);
            button5.TabIndex = 0;
            button5.Text = "BUY";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(191, 4);
            label7.Name = "label7";
            label7.Size = new Size(0, 25);
            label7.TabIndex = 7;
            label7.Click += label7_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.SteelBlue;
            button6.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button6.ForeColor = SystemColors.ButtonHighlight;
            button6.Location = new Point(780, 105);
            button6.Name = "button6";
            button6.Size = new Size(156, 89);
            button6.TabIndex = 8;
            button6.Text = "SELL";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ControlLight;
            label8.Location = new Point(191, 0);
            label8.Name = "label8";
            label8.Size = new Size(68, 32);
            label8.TabIndex = 9;
            label8.Text = "AAPL";
            label8.Click += label8_TextChanged;
            // 
            // button4
            // 
            button4.BackColor = Color.SteelBlue;
            button4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button4.ForeColor = SystemColors.ButtonHighlight;
            button4.Location = new Point(820, 200);
            button4.Name = "button4";
            button4.Size = new Size(116, 33);
            button4.TabIndex = 10;
            button4.Text = "Refresh info";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click_1;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label12.ForeColor = SystemColors.ButtonHighlight;
            label12.Location = new Point(437, 297);
            label12.Name = "label12";
            label12.Size = new Size(139, 25);
            label12.TabIndex = 15;
            label12.Text = "Cash Available:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label13.ForeColor = SystemColors.ButtonHighlight;
            label13.Location = new Point(191, 297);
            label13.Name = "label13";
            label13.Size = new Size(237, 25);
            label13.TabIndex = 14;
            label13.Text = "This current stock value is :";
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(936, 498);
            Controls.Add(label12);
            Controls.Add(button4);
            Controls.Add(label13);
            Controls.Add(label8);
            Controls.Add(button6);
            Controls.Add(label7);
            Controls.Add(button5);
            Controls.Add(formsPlot1);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form3";
            Text = " ";
            Load += Form3_Load;
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSource2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Button TPFButton;
        private Button button3;
        private Button button2;
        private Button button1;
        private Panel panel2;
        private Label label1;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label6;
        private BindingSource bindingSource1;
        private BindingSource bindingSource2;
        private ScottPlot.WinForms.FormsPlot formsPlot1;
        private Button button5;
        private Label label7;
        private Button button6;
        public Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Button button4;
        private Label label12;
        private Label label13;
    }
}