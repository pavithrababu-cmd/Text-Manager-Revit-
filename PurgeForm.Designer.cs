namespace TextSize
{
    partial class PurgeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PurgeForm));
            this.listBox_unused = new System.Windows.Forms.ListBox();
            this.listBox_unused1 = new System.Windows.Forms.ListBox();
            this.button_increase = new System.Windows.Forms.Button();
            this.button_decrease = new System.Windows.Forms.Button();
            this.button_purge = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBox_unused
            // 
            this.listBox_unused.FormattingEnabled = true;
            this.listBox_unused.Location = new System.Drawing.Point(12, 45);
            this.listBox_unused.Name = "listBox_unused";
            this.listBox_unused.Size = new System.Drawing.Size(298, 407);
            this.listBox_unused.TabIndex = 0;
            this.listBox_unused.SelectedIndexChanged += new System.EventHandler(this.listBox_unused_SelectedIndexChanged);
            // 
            // listBox_unused1
            // 
            this.listBox_unused1.FormattingEnabled = true;
            this.listBox_unused1.Location = new System.Drawing.Point(397, 45);
            this.listBox_unused1.Name = "listBox_unused1";
            this.listBox_unused1.Size = new System.Drawing.Size(298, 407);
            this.listBox_unused1.TabIndex = 1;
            // 
            // button_increase
            // 
            this.button_increase.Location = new System.Drawing.Point(326, 193);
            this.button_increase.Name = "button_increase";
            this.button_increase.Size = new System.Drawing.Size(55, 23);
            this.button_increase.TabIndex = 2;
            this.button_increase.Text = ">>";
            this.button_increase.UseVisualStyleBackColor = true;
            this.button_increase.Click += new System.EventHandler(this.button_increase_Click_1);
            // 
            // button_decrease
            // 
            this.button_decrease.Location = new System.Drawing.Point(326, 262);
            this.button_decrease.Name = "button_decrease";
            this.button_decrease.Size = new System.Drawing.Size(55, 23);
            this.button_decrease.TabIndex = 3;
            this.button_decrease.Text = "<<";
            this.button_decrease.UseVisualStyleBackColor = true;
            this.button_decrease.Click += new System.EventHandler(this.button_decrease_Click_1);
            // 
            // button_purge
            // 
            this.button_purge.Location = new System.Drawing.Point(578, 479);
            this.button_purge.Name = "button_purge";
            this.button_purge.Size = new System.Drawing.Size(104, 23);
            this.button_purge.TabIndex = 4;
            this.button_purge.Text = "PURGE TEXT";
            this.button_purge.UseVisualStyleBackColor = true;
            this.button_purge.Click += new System.EventHandler(this.button_purge_Click);
            // 
            // PurgeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(707, 528);
            this.Controls.Add(this.button_purge);
            this.Controls.Add(this.button_decrease);
            this.Controls.Add(this.button_increase);
            this.Controls.Add(this.listBox_unused1);
            this.Controls.Add(this.listBox_unused);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "PurgeForm";
            this.Text = "Purge Text";
            this.Load += new System.EventHandler(this.PurgeForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listBox_unused;
        private System.Windows.Forms.ListBox listBox_unused1;
        private System.Windows.Forms.Button button_increase;
        private System.Windows.Forms.Button button_decrease;
        private System.Windows.Forms.Button button_purge;
    }
}