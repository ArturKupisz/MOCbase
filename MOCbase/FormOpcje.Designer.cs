namespace MOCbase
{
    partial class FormOpcje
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
            chkDarkMode = new CheckBox();
            SuspendLayout();
            // 
            // chkDarkMode
            // 
            chkDarkMode.AutoSize = true;
            chkDarkMode.Location = new Point(135, 99);
            chkDarkMode.Name = "chkDarkMode";
            chkDarkMode.Size = new Size(156, 19);
            chkDarkMode.TabIndex = 0;
            chkDarkMode.Text = "Dark Mode / Light Mode";
            chkDarkMode.UseVisualStyleBackColor = true;
            // 
            // FormOpcje
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 661);
            Controls.Add(chkDarkMode);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "FormOpcje";
            StartPosition = FormStartPosition.CenterParent;
            Text = "MOCbase";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkDarkMode;
    }
}