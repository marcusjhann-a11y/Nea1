namespace NEA1
{
    partial class DailyPriceChange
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
            tmrDay = new System.Windows.Forms.Timer(components);
            lstPrices = new ListBox();
            SuspendLayout();
            // 
            // tmrDay
            // 
            tmrDay.Interval = 1000;
            tmrDay.Tick += tmrDay_Tick;
            // 
            // lstPrices
            // 
            lstPrices.FormattingEnabled = true;
            lstPrices.Location = new Point(12, 14);
            lstPrices.Name = "lstPrices";
            lstPrices.Size = new Size(152, 424);
            lstPrices.TabIndex = 0;
            // 
            // DailyPriceChange
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(222, 450);
            Controls.Add(lstPrices);
            Name = "DailyPriceChange";
            Text = "DailyPriceChange";
            Load += DailyPriceChange_Load;
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer tmrDay;
        private ListBox lstPrices;
    }
}