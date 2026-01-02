namespace TextSize
{
    partial class ReplaceTextForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReplaceTextForm));
            this.label_alltext = new System.Windows.Forms.Label();
            this.label_replacetext = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.checkedListBox1 = new System.Windows.Forms.CheckedListBox();
            this.button_replace = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_alltext
            // 
            this.label_alltext.AutoSize = true;
            this.label_alltext.Location = new System.Drawing.Point(12, 9);
            this.label_alltext.Name = "label_alltext";
            this.label_alltext.Size = new System.Drawing.Size(152, 13);
            this.label_alltext.TabIndex = 0;
            this.label_alltext.Text = "SELECT TEXT TO REPLACE:";
            // 
            // label_replacetext
            // 
            this.label_replacetext.AutoSize = true;
            this.label_replacetext.Location = new System.Drawing.Point(313, 9);
            this.label_replacetext.Name = "label_replacetext";
            this.label_replacetext.Size = new System.Drawing.Size(149, 13);
            this.label_replacetext.TabIndex = 1;
            this.label_replacetext.Text = "REPLACE WITH TEXT SIZE:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.listBox1);
            this.panel1.Controls.Add(this.checkedListBox1);
            this.panel1.Location = new System.Drawing.Point(12, 36);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(555, 445);
            this.panel1.TabIndex = 2;
            // 
            // listBox1
            // 
            this.listBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(295, 0);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(260, 445);
            this.listBox1.TabIndex = 1;
            // 
            // checkedListBox1
            // 
            this.checkedListBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.checkedListBox1.FormattingEnabled = true;
            this.checkedListBox1.Location = new System.Drawing.Point(0, 0);
            this.checkedListBox1.Name = "checkedListBox1";
            this.checkedListBox1.Size = new System.Drawing.Size(268, 445);
            this.checkedListBox1.TabIndex = 0;
            // 
            // button_replace
            // 
            this.button_replace.Location = new System.Drawing.Point(481, 487);
            this.button_replace.Name = "button_replace";
            this.button_replace.Size = new System.Drawing.Size(86, 34);
            this.button_replace.TabIndex = 3;
            this.button_replace.Text = "REPLACE";
            this.button_replace.UseVisualStyleBackColor = true;
            this.button_replace.Click += new System.EventHandler(this.button_replace_Click);
            // 
            // ReplaceTextForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 533);
            this.Controls.Add(this.button_replace);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label_replacetext);
            this.Controls.Add(this.label_alltext);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ReplaceTextForm";
            this.Text = "ReplaceText";
            this.Load += new System.EventHandler(this.ReplaceTextSizeTypesForm_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label_alltext;
        private System.Windows.Forms.Label label_replacetext;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.CheckedListBox checkedListBox1;
        private System.Windows.Forms.Button button_replace;
    }
}