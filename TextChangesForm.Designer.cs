namespace TextSize
{
    partial class TextChangesForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TextChangesForm));
            this.label_highlight = new System.Windows.Forms.Label();
            this.button_Highlight = new System.Windows.Forms.Button();
            this.panel_highlight = new System.Windows.Forms.Panel();
            this.highlight_description = new System.Windows.Forms.Label();
            this.comboBox_highlight = new System.Windows.Forms.ComboBox();
            this.panel_replace = new System.Windows.Forms.Panel();
            this.button_replace = new System.Windows.Forms.Button();
            this.replace_description = new System.Windows.Forms.Label();
            this.label_replace = new System.Windows.Forms.Label();
            this.panel_view = new System.Windows.Forms.Panel();
            this.button_text_per_view = new System.Windows.Forms.Button();
            this.view_description = new System.Windows.Forms.Label();
            this.label_view = new System.Windows.Forms.Label();
            this.panel_purge = new System.Windows.Forms.Panel();
            this.button_purge = new System.Windows.Forms.Button();
            this.purge_description = new System.Windows.Forms.Label();
            this.label_purge = new System.Windows.Forms.Label();
            this.panel_highlight.SuspendLayout();
            this.panel_replace.SuspendLayout();
            this.panel_view.SuspendLayout();
            this.panel_purge.SuspendLayout();
            this.SuspendLayout();
            // 
            // label_highlight
            // 
            this.label_highlight.AutoSize = true;
            this.label_highlight.Location = new System.Drawing.Point(12, 17);
            this.label_highlight.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_highlight.Name = "label_highlight";
            this.label_highlight.Size = new System.Drawing.Size(120, 16);
            this.label_highlight.TabIndex = 0;
            this.label_highlight.Text = "HIGHLIGHT TEXT:";
            this.label_highlight.Click += new System.EventHandler(this.lbl_highlight_Click);
            // 
            // button_Highlight
            // 
            this.button_Highlight.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_Highlight.Location = new System.Drawing.Point(428, 68);
            this.button_Highlight.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_Highlight.Name = "button_Highlight";
            this.button_Highlight.Size = new System.Drawing.Size(161, 28);
            this.button_Highlight.TabIndex = 1;
            this.button_Highlight.Text = "HIGHLIGHT";
            this.button_Highlight.UseVisualStyleBackColor = true;
            this.button_Highlight.Click += new System.EventHandler(this.button_Highlight_Click);
            // 
            // panel_highlight
            // 
            this.panel_highlight.BackColor = System.Drawing.SystemColors.HighlightText;
            this.panel_highlight.Controls.Add(this.highlight_description);
            this.panel_highlight.Controls.Add(this.comboBox_highlight);
            this.panel_highlight.Controls.Add(this.button_Highlight);
            this.panel_highlight.Controls.Add(this.label_highlight);
            this.panel_highlight.Location = new System.Drawing.Point(4, 15);
            this.panel_highlight.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_highlight.Name = "panel_highlight";
            this.panel_highlight.Size = new System.Drawing.Size(625, 123);
            this.panel_highlight.TabIndex = 2;
            // 
            // highlight_description
            // 
            this.highlight_description.AutoSize = true;
            this.highlight_description.Location = new System.Drawing.Point(13, 64);
            this.highlight_description.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.highlight_description.Name = "highlight_description";
            this.highlight_description.Size = new System.Drawing.Size(331, 48);
            this.highlight_description.TabIndex = 3;
            this.highlight_description.Text = "USED TO HIGHLIGHT TEXT USING SELECTED SIZE\r\n\r\n\r\n";
            this.highlight_description.Click += new System.EventHandler(this.highlight_description_Click);
            // 
            // comboBox_highlight
            // 
            this.comboBox_highlight.FormattingEnabled = true;
            this.comboBox_highlight.Location = new System.Drawing.Point(380, 17);
            this.comboBox_highlight.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboBox_highlight.Name = "comboBox_highlight";
            this.comboBox_highlight.Size = new System.Drawing.Size(208, 24);
            this.comboBox_highlight.TabIndex = 2;
            this.comboBox_highlight.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // panel_replace
            // 
            this.panel_replace.BackColor = System.Drawing.SystemColors.HighlightText;
            this.panel_replace.Controls.Add(this.button_replace);
            this.panel_replace.Controls.Add(this.replace_description);
            this.panel_replace.Controls.Add(this.label_replace);
            this.panel_replace.Location = new System.Drawing.Point(4, 145);
            this.panel_replace.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_replace.Name = "panel_replace";
            this.panel_replace.Size = new System.Drawing.Size(625, 123);
            this.panel_replace.TabIndex = 3;
            // 
            // button_replace
            // 
            this.button_replace.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_replace.Location = new System.Drawing.Point(428, 34);
            this.button_replace.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_replace.Name = "button_replace";
            this.button_replace.Size = new System.Drawing.Size(161, 28);
            this.button_replace.TabIndex = 2;
            this.button_replace.Text = "REPLACE TEXT";
            this.button_replace.UseVisualStyleBackColor = true;
            this.button_replace.Click += new System.EventHandler(this.button_replace_Click);
            // 
            // replace_description
            // 
            this.replace_description.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.replace_description.Location = new System.Drawing.Point(13, 41);
            this.replace_description.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.replace_description.Name = "replace_description";
            this.replace_description.Size = new System.Drawing.Size(361, 42);
            this.replace_description.TabIndex = 1;
            this.replace_description.Text = "REPLACE TEXT SIZE TYPES FROM EXISTING TYPE TO ANOTHER TEXT TYPE\r\n\r\n";
            this.replace_description.Click += new System.EventHandler(this.label1_Click);
            // 
            // label_replace
            // 
            this.label_replace.AutoSize = true;
            this.label_replace.Location = new System.Drawing.Point(12, 14);
            this.label_replace.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_replace.Name = "label_replace";
            this.label_replace.Size = new System.Drawing.Size(113, 16);
            this.label_replace.TabIndex = 0;
            this.label_replace.Text = "REPLACE TEXT :";
            this.label_replace.Click += new System.EventHandler(this.label_replace_Click);
            // 
            // panel_view
            // 
            this.panel_view.BackColor = System.Drawing.SystemColors.HighlightText;
            this.panel_view.Controls.Add(this.button_text_per_view);
            this.panel_view.Controls.Add(this.view_description);
            this.panel_view.Controls.Add(this.label_view);
            this.panel_view.Location = new System.Drawing.Point(4, 276);
            this.panel_view.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_view.Name = "panel_view";
            this.panel_view.Size = new System.Drawing.Size(625, 123);
            this.panel_view.TabIndex = 4;
            // 
            // button_text_per_view
            // 
            this.button_text_per_view.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_text_per_view.Location = new System.Drawing.Point(428, 50);
            this.button_text_per_view.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_text_per_view.Name = "button_text_per_view";
            this.button_text_per_view.Size = new System.Drawing.Size(161, 28);
            this.button_text_per_view.TabIndex = 2;
            this.button_text_per_view.Text = "TEXT VIEW";
            this.button_text_per_view.UseVisualStyleBackColor = true;
            this.button_text_per_view.Click += new System.EventHandler(this.button_text_per_view_Click);
            // 
            // view_description
            // 
            this.view_description.Location = new System.Drawing.Point(13, 50);
            this.view_description.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.view_description.Name = "view_description";
            this.view_description.Size = new System.Drawing.Size(364, 60);
            this.view_description.TabIndex = 1;
            this.view_description.Text = "TEXT TYPES PER VIEW HELPS TO FIND TEXT TYPES USED IN EACH AND EVERY VIEW";
            // 
            // label_view
            // 
            this.label_view.AutoSize = true;
            this.label_view.Location = new System.Drawing.Point(13, 17);
            this.label_view.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_view.Name = "label_view";
            this.label_view.Size = new System.Drawing.Size(161, 16);
            this.label_view.TabIndex = 0;
            this.label_view.Text = "TEXT TYPES PER VIEW:";
            // 
            // panel_purge
            // 
            this.panel_purge.BackColor = System.Drawing.SystemColors.HighlightText;
            this.panel_purge.Controls.Add(this.button_purge);
            this.panel_purge.Controls.Add(this.purge_description);
            this.panel_purge.Controls.Add(this.label_purge);
            this.panel_purge.Location = new System.Drawing.Point(4, 406);
            this.panel_purge.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel_purge.Name = "panel_purge";
            this.panel_purge.Size = new System.Drawing.Size(625, 123);
            this.panel_purge.TabIndex = 5;
            // 
            // button_purge
            // 
            this.button_purge.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_purge.ForeColor = System.Drawing.Color.Black;
            this.button_purge.Location = new System.Drawing.Point(428, 30);
            this.button_purge.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.button_purge.Name = "button_purge";
            this.button_purge.Size = new System.Drawing.Size(161, 28);
            this.button_purge.TabIndex = 2;
            this.button_purge.Text = "PURGE TEXT";
            this.button_purge.UseVisualStyleBackColor = true;
            this.button_purge.Click += new System.EventHandler(this.button_purge_Click);
            // 
            // purge_description
            // 
            this.purge_description.Location = new System.Drawing.Point(13, 48);
            this.purge_description.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.purge_description.Name = "purge_description";
            this.purge_description.Size = new System.Drawing.Size(333, 46);
            this.purge_description.TabIndex = 1;
            this.purge_description.Text = "USED TO PURGE THE UNUSED TEXT IN THE EXISTING MODEL";
            // 
            // label_purge
            // 
            this.label_purge.AutoSize = true;
            this.label_purge.Location = new System.Drawing.Point(13, 17);
            this.label_purge.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label_purge.Name = "label_purge";
            this.label_purge.Size = new System.Drawing.Size(96, 16);
            this.label_purge.TabIndex = 0;
            this.label_purge.Text = "PURGE TEXT:";
            // 
            // TextChangesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(632, 537);
            this.Controls.Add(this.panel_purge);
            this.Controls.Add(this.panel_view);
            this.Controls.Add(this.panel_replace);
            this.Controls.Add(this.panel_highlight);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "TextChangesForm";
            this.Text = "Text Changes Form";
            this.Load += new System.EventHandler(this.PurgeTextSizeForm_Load);
            this.panel_highlight.ResumeLayout(false);
            this.panel_highlight.PerformLayout();
            this.panel_replace.ResumeLayout(false);
            this.panel_replace.PerformLayout();
            this.panel_view.ResumeLayout(false);
            this.panel_view.PerformLayout();
            this.panel_purge.ResumeLayout(false);
            this.panel_purge.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label_highlight;
        private System.Windows.Forms.Button button_Highlight;
        private System.Windows.Forms.Panel panel_highlight;
        private System.Windows.Forms.Label highlight_description;
        private System.Windows.Forms.ComboBox comboBox_highlight;
        private System.Windows.Forms.Panel panel_replace;
        private System.Windows.Forms.Label replace_description;
        private System.Windows.Forms.Label label_replace;
        private System.Windows.Forms.Button button_replace;
        private System.Windows.Forms.Panel panel_view;
        private System.Windows.Forms.Button button_text_per_view;
        private System.Windows.Forms.Label view_description;
        private System.Windows.Forms.Label label_view;
        private System.Windows.Forms.Panel panel_purge;
        private System.Windows.Forms.Button button_purge;
        private System.Windows.Forms.Label purge_description;
        private System.Windows.Forms.Label label_purge;
    }
}