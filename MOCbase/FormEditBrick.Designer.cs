namespace MOCbase
{
    partial class FormEditBrick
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
            picPreview = new PictureBox();
            btnChooseImage = new Button();
            txtSerial = new TextBox();
            txtColor = new TextBox();
            txtWeight = new TextBox();
            btnSave = new Button();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            SuspendLayout();
            // 
            // picPreview
            // 
            picPreview.Location = new Point(128, 12);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(120, 120);
            picPreview.TabIndex = 0;
            picPreview.TabStop = false;
            // 
            // btnChooseImage
            // 
            btnChooseImage.Location = new Point(118, 147);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(144, 23);
            btnChooseImage.TabIndex = 1;
            btnChooseImage.Text = "Choose a picture";
            btnChooseImage.UseVisualStyleBackColor = true;
            btnChooseImage.Click += btnChooseImage_Click;
            // 
            // txtSerial
            // 
            txtSerial.Location = new Point(128, 190);
            txtSerial.Name = "txtSerial";
            txtSerial.Size = new Size(120, 23);
            txtSerial.TabIndex = 2;
            // 
            // txtColor
            // 
            txtColor.Location = new Point(128, 228);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(120, 23);
            txtColor.TabIndex = 3;
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(128, 266);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(120, 23);
            txtWeight.TabIndex = 4;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(128, 316);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 23);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save Changes";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // FormEditBrick
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 411);
            Controls.Add(btnSave);
            Controls.Add(txtWeight);
            Controls.Add(txtColor);
            Controls.Add(txtSerial);
            Controls.Add(btnChooseImage);
            Controls.Add(picPreview);
            Name = "FormEditBrick";
            StartPosition = FormStartPosition.CenterParent;
            Text = "FormEditBrick";
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPreview;
        private Button btnChooseImage;
        private TextBox txtSerial;
        private TextBox txtColor;
        private TextBox txtWeight;
        private Button btnSave;
    }
}