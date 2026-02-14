namespace Talabucon_Lamar
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.FirstName = new System.Windows.Forms.Label();
            this.LastName = new System.Windows.Forms.Label();
            this.firstnameTB = new System.Windows.Forms.TextBox();
            this.LastNameTB = new System.Windows.Forms.TextBox();
            this.EnterButton = new System.Windows.Forms.Button();
            this.outputFN = new System.Windows.Forms.Label();
            this.outputLN = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // FirstName
            // 
            this.FirstName.AutoSize = true;
            this.FirstName.BackColor = System.Drawing.Color.Transparent;
            this.FirstName.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FirstName.ForeColor = System.Drawing.SystemColors.WindowText;
            this.FirstName.Location = new System.Drawing.Point(165, 203);
            this.FirstName.Name = "FirstName";
            this.FirstName.Size = new System.Drawing.Size(177, 29);
            this.FirstName.TabIndex = 0;
            this.FirstName.Text = "First Name: ";
            this.FirstName.Click += new System.EventHandler(this.label1_Click);
            // 
            // LastName
            // 
            this.LastName.AutoSize = true;
            this.LastName.BackColor = System.Drawing.Color.Transparent;
            this.LastName.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LastName.ForeColor = System.Drawing.SystemColors.WindowText;
            this.LastName.Location = new System.Drawing.Point(165, 262);
            this.LastName.Name = "LastName";
            this.LastName.Size = new System.Drawing.Size(172, 29);
            this.LastName.TabIndex = 1;
            this.LastName.Text = "Last Name: ";
            // 
            // firstnameTB
            // 
            this.firstnameTB.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.firstnameTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.firstnameTB.Location = new System.Drawing.Point(352, 203);
            this.firstnameTB.Name = "firstnameTB";
            this.firstnameTB.Size = new System.Drawing.Size(179, 26);
            this.firstnameTB.TabIndex = 2;
            // 
            // LastNameTB
            // 
            this.LastNameTB.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.LastNameTB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LastNameTB.Location = new System.Drawing.Point(352, 262);
            this.LastNameTB.Name = "LastNameTB";
            this.LastNameTB.Size = new System.Drawing.Size(179, 26);
            this.LastNameTB.TabIndex = 3;
            // 
            // EnterButton
            // 
            this.EnterButton.BackColor = System.Drawing.SystemColors.InactiveCaption;
            this.EnterButton.Location = new System.Drawing.Point(282, 327);
            this.EnterButton.Name = "EnterButton";
            this.EnterButton.Size = new System.Drawing.Size(124, 37);
            this.EnterButton.TabIndex = 4;
            this.EnterButton.Text = "ENTER";
            this.EnterButton.UseVisualStyleBackColor = false;
            this.EnterButton.Click += new System.EventHandler(this.EnterButton_Click);
            // 
            // outputFN
            // 
            this.outputFN.AutoSize = true;
            this.outputFN.Location = new System.Drawing.Point(570, 205);
            this.outputFN.Name = "outputFN";
            this.outputFN.Size = new System.Drawing.Size(49, 19);
            this.outputFN.TabIndex = 5;
            this.outputFN.Text = "label1";
            // 
            // outputLN
            // 
            this.outputLN.AutoSize = true;
            this.outputLN.Location = new System.Drawing.Point(570, 269);
            this.outputLN.Name = "outputLN";
            this.outputLN.Size = new System.Drawing.Size(49, 19);
            this.outputLN.TabIndex = 6;
            this.outputLN.Text = "label2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(684, 461);
            this.Controls.Add(this.outputLN);
            this.Controls.Add(this.outputFN);
            this.Controls.Add(this.EnterButton);
            this.Controls.Add(this.LastNameTB);
            this.Controls.Add(this.firstnameTB);
            this.Controls.Add(this.LastName);
            this.Controls.Add(this.FirstName);
            this.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximumSize = new System.Drawing.Size(700, 500);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(120);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Wonyoung";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label FirstName;
        private System.Windows.Forms.Label LastName;
        private System.Windows.Forms.Button EnterButton;
        public System.Windows.Forms.TextBox firstnameTB;
        public System.Windows.Forms.TextBox LastNameTB;
        private System.Windows.Forms.Label outputFN;
        private System.Windows.Forms.Label outputLN;
    }
}

