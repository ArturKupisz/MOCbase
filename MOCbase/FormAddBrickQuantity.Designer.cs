namespace MOCbase
{
    partial class FormAddBrickQuantity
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
            chkByWeight = new CheckBox();
            lblMode = new Label();
            txtValue = new TextBox();
            btnOK = new Button();
            lblPreview = new Label();
            SuspendLayout();
            // 
            // chkByWeight
            // 
            chkByWeight.AutoSize = true;
            chkByWeight.Location = new Point(130, 123);
            chkByWeight.Name = "chkByWeight";
            chkByWeight.Size = new Size(103, 19);
            chkByWeight.TabIndex = 0;
            chkByWeight.Text = "Add by weight";
            chkByWeight.UseVisualStyleBackColor = true;
            chkByWeight.CheckedChanged += chkByWeight_CheckedChanged;
            // 
            // lblMode
            // 
            lblMode.AutoSize = true;
            lblMode.Location = new Point(130, 30);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(128, 15);
            lblMode.TabIndex = 1;
            lblMode.Text = "Enter quantity / weight";
            // 
            // txtValue
            // 
            txtValue.Location = new Point(130, 65);
            txtValue.Name = "txtValue";
            txtValue.Size = new Size(200, 23);
            txtValue.TabIndex = 2;
            txtValue.TextChanged += txtValue_TextChanged;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(129, 185);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(201, 23);
            btnOK.TabIndex = 3;
            btnOK.Text = "Assign Bricks";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // lblPreview
            // 
            lblPreview.AutoSize = true;
            lblPreview.Location = new Point(147, 91);
            lblPreview.Name = "lblPreview";
            lblPreview.Size = new Size(16, 15);
            lblPreview.TabIndex = 4;
            lblPreview.Text = "...";
            // 
            // FormAddBrickQuantity
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 361);
            Controls.Add(lblPreview);
            Controls.Add(btnOK);
            Controls.Add(txtValue);
            Controls.Add(lblMode);
            Controls.Add(chkByWeight);
            Name = "FormAddBrickQuantity";
            StartPosition = FormStartPosition.CenterParent;
            Text = "MOCbase";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox chkByWeight;
        private Label lblMode;
        private TextBox txtValue;
        private Button btnOK;
        private Label lblPreview;
    }
}