namespace lab
{
    partial class frmOlympic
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
            CountryBox = new TextBox();
            groupBox1 = new GroupBox();
            ResultBox = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            AddCountryButton = new Button();
            BronzeBox = new TextBox();
            SilverBox = new TextBox();
            GoldBox = new TextBox();
            AthletesBox = new TextBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // CountryBox
            // 
            CountryBox.Location = new Point(153, 29);
            CountryBox.Margin = new Padding(4);
            CountryBox.Name = "CountryBox";
            CountryBox.Size = new Size(170, 34);
            CountryBox.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ResultBox);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(AddCountryButton);
            groupBox1.Controls.Add(BronzeBox);
            groupBox1.Controls.Add(SilverBox);
            groupBox1.Controls.Add(GoldBox);
            groupBox1.Controls.Add(AthletesBox);
            groupBox1.Controls.Add(CountryBox);
            groupBox1.Location = new Point(16, 13);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(678, 393);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Олімпійський залік";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // ResultBox
            // 
            ResultBox.Location = new Point(344, 29);
            ResultBox.Multiline = true;
            ResultBox.Name = "ResultBox";
            ResultBox.Size = new Size(327, 344);
            ResultBox.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 204);
            label5.Name = "label5";
            label5.Size = new Size(82, 28);
            label5.TabIndex = 10;
            label5.Text = "Бронза:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 162);
            label4.Name = "label4";
            label4.Size = new Size(80, 28);
            label4.TabIndex = 9;
            label4.Text = "Срібло:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 120);
            label3.Name = "label3";
            label3.Size = new Size(82, 28);
            label3.TabIndex = 8;
            label3.Text = "Золото:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 78);
            label2.Name = "label2";
            label2.Size = new Size(133, 28);
            label2.TabIndex = 7;
            label2.Text = "Спортсменів:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 35);
            label1.Name = "label1";
            label1.Size = new Size(77, 28);
            label1.TabIndex = 6;
            label1.Text = "Країна:";
            // 
            // AddCountryButton
            // 
            AddCountryButton.Location = new Point(43, 276);
            AddCountryButton.Margin = new Padding(4);
            AddCountryButton.Name = "AddCountryButton";
            AddCountryButton.Size = new Size(206, 41);
            AddCountryButton.TabIndex = 5;
            AddCountryButton.Text = "Додати країну";
            AddCountryButton.UseVisualStyleBackColor = true;
            AddCountryButton.Click += AddCountryButton_Click;
            // 
            // BronzeBox
            // 
            BronzeBox.Location = new Point(153, 198);
            BronzeBox.Margin = new Padding(4);
            BronzeBox.Name = "BronzeBox";
            BronzeBox.Size = new Size(170, 34);
            BronzeBox.TabIndex = 4;
            // 
            // SilverBox
            // 
            SilverBox.Location = new Point(153, 156);
            SilverBox.Margin = new Padding(4);
            SilverBox.Name = "SilverBox";
            SilverBox.Size = new Size(170, 34);
            SilverBox.TabIndex = 3;
            // 
            // GoldBox
            // 
            GoldBox.Location = new Point(153, 114);
            GoldBox.Margin = new Padding(4);
            GoldBox.Name = "GoldBox";
            GoldBox.Size = new Size(170, 34);
            GoldBox.TabIndex = 2;
            // 
            // AthletesBox
            // 
            AthletesBox.Location = new Point(153, 72);
            AthletesBox.Margin = new Padding(4);
            AthletesBox.Name = "AthletesBox";
            AthletesBox.Size = new Size(170, 34);
            AthletesBox.TabIndex = 1;
            // 
            // frmOlympic
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 630);
            Controls.Add(groupBox1);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "frmOlympic";
            Text = "Олімпійський залік";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox CountryBox;
        private GroupBox groupBox1;
        private Button AddCountryButton;
        private TextBox BronzeBox;
        private TextBox SilverBox;
        private TextBox GoldBox;
        private TextBox AthletesBox;
        private TextBox ResultBox;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}
