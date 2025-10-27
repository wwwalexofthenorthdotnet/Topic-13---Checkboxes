namespace Topic_13___Checkboxes
{
    partial class mainForm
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
            this.lblInstructions = new System.Windows.Forms.Label();
            this.chkStarTrek = new System.Windows.Forms.CheckBox();
            this.chkStarWars = new System.Windows.Forms.CheckBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblResults = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Location = new System.Drawing.Point(58, 23);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(125, 13);
            this.lblInstructions.TabIndex = 0;
            this.lblInstructions.Text = "Please make a selection:";
            // 
            // chkStarTrek
            // 
            this.chkStarTrek.AutoSize = true;
            this.chkStarTrek.Location = new System.Drawing.Point(43, 67);
            this.chkStarTrek.Name = "chkStarTrek";
            this.chkStarTrek.Size = new System.Drawing.Size(70, 17);
            this.chkStarTrek.TabIndex = 1;
            this.chkStarTrek.Text = "Star Trek";
            this.chkStarTrek.UseVisualStyleBackColor = true;
            // 
            // chkStarWars
            // 
            this.chkStarWars.AutoSize = true;
            this.chkStarWars.Location = new System.Drawing.Point(147, 67);
            this.chkStarWars.Name = "chkStarWars";
            this.chkStarWars.Size = new System.Drawing.Size(73, 17);
            this.chkStarWars.TabIndex = 2;
            this.chkStarWars.Text = "Star Wars";
            this.chkStarWars.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(89, 90);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(75, 23);
            this.btnSubmit.TabIndex = 3;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // lblResults
            // 
            this.lblResults.AutoSize = true;
            this.lblResults.Location = new System.Drawing.Point(40, 139);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(48, 13);
            this.lblResults.TabIndex = 4;
            this.lblResults.Text = "Results: ";
            // 
            // mainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(252, 199);
            this.Controls.Add(this.lblResults);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.chkStarWars);
            this.Controls.Add(this.chkStarTrek);
            this.Controls.Add(this.lblInstructions);
            this.Name = "mainForm";
            this.Text = "Star Trek or Star Wars";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.CheckBox chkStarTrek;
        private System.Windows.Forms.CheckBox chkStarWars;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblResults;
    }
}

