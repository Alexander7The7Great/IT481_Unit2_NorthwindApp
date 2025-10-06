namespace Presentation_Layer_2_
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.GetCustomerCount = new System.Windows.Forms.Button();
            this.GetCustomerNames = new System.Windows.Forms.Button();
            this.lblCustomerCount = new System.Windows.Forms.Label();
            this.lstCustomerNames = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // GetCustomerCount
            // 
            this.GetCustomerCount.Location = new System.Drawing.Point(26, 21);
            this.GetCustomerCount.Name = "GetCustomerCount";
            this.GetCustomerCount.Size = new System.Drawing.Size(155, 36);
            this.GetCustomerCount.TabIndex = 0;
            this.GetCustomerCount.Text = "Get Customer Count";
            this.GetCustomerCount.UseVisualStyleBackColor = true;
            this.GetCustomerCount.Click += new System.EventHandler(this.GetCustomerCount_Click);
            // 
            // GetCustomerNames
            // 
            this.GetCustomerNames.Location = new System.Drawing.Point(26, 235);
            this.GetCustomerNames.Name = "GetCustomerNames";
            this.GetCustomerNames.Size = new System.Drawing.Size(156, 34);
            this.GetCustomerNames.TabIndex = 1;
            this.GetCustomerNames.Text = "Get Customer Names";
            this.GetCustomerNames.UseVisualStyleBackColor = true;
            this.GetCustomerNames.Click += new System.EventHandler(this.GetCustomerNames_Click);
            // 
            // lblCustomerCount
            // 
            this.lblCustomerCount.AutoSize = true;
            this.lblCustomerCount.Location = new System.Drawing.Point(26, 75);
            this.lblCustomerCount.Name = "lblCustomerCount";
            this.lblCustomerCount.Size = new System.Drawing.Size(0, 13);
            this.lblCustomerCount.TabIndex = 2;
            // 
            // lstCustomerNames
            // 
            this.lstCustomerNames.FormattingEnabled = true;
            this.lstCustomerNames.Location = new System.Drawing.Point(33, 294);
            this.lstCustomerNames.Name = "lstCustomerNames";
            this.lstCustomerNames.Size = new System.Drawing.Size(705, 82);
            this.lstCustomerNames.TabIndex = 3;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(840, 450);
            this.Controls.Add(this.lstCustomerNames);
            this.Controls.Add(this.lblCustomerCount);
            this.Controls.Add(this.GetCustomerNames);
            this.Controls.Add(this.GetCustomerCount);
            this.Name = "Form1";
            this.Text = "Customer Viewer";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button GetCustomerCount;
        private System.Windows.Forms.Button GetCustomerNames;
        private System.Windows.Forms.Label lblCustomerCount;
        private System.Windows.Forms.ListBox lstCustomerNames;
    }
}


