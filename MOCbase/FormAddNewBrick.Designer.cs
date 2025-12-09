namespace MOCbase
{
    partial class FormAddNewBrick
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
            txtSerial = new TextBox();
            txtColor = new TextBox();
            txtWeight = new TextBox();
            lblSerial = new Label();
            lblColor = new Label();
            lblWeight = new Label();
            btnCreate = new Button();
            btnChooseImage = new Button();
            picPreview = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            SuspendLayout();
            // 
            // txtSerial
            // 
            txtSerial.Location = new Point(153, 202);
            txtSerial.MaxLength = 50;
            txtSerial.Name = "txtSerial";
            txtSerial.Size = new Size(100, 23);
            txtSerial.TabIndex = 0;
            // 
            // txtColor
            // 
            txtColor.Location = new Point(153, 241);
            txtColor.Name = "txtColor";
            txtColor.Size = new Size(100, 23);
            txtColor.TabIndex = 1;
            // 
            // txtWeight
            // 
            txtWeight.Location = new Point(153, 279);
            txtWeight.Name = "txtWeight";
            txtWeight.Size = new Size(100, 23);
            txtWeight.TabIndex = 2;
            // 
            // lblSerial
            // 
            lblSerial.AutoSize = true;
            lblSerial.Location = new Point(12, 205);
            lblSerial.Name = "lblSerial";
            lblSerial.Size = new Size(112, 15);
            lblSerial.TabIndex = 3;
            lblSerial.Text = "Enter Serial Number";
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Location = new Point(61, 244);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(66, 15);
            lblColor.TabIndex = 4;
            lblColor.Text = "Enter Color";
            lblColor.Click += lblColor_Click;
            // 
            // lblWeight
            // 
            lblWeight.AutoSize = true;
            lblWeight.Location = new Point(34, 282);
            lblWeight.Name = "lblWeight";
            lblWeight.Size = new Size(93, 15);
            lblWeight.TabIndex = 5;
            lblWeight.Text = "Enter Weight (g)";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(125, 335);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(133, 23);
            btnCreate.TabIndex = 6;
            btnCreate.Text = "Add Brick";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnChooseImage
            // 
            btnChooseImage.Location = new Point(125, 148);
            btnChooseImage.Name = "btnChooseImage";
            btnChooseImage.Size = new Size(149, 23);
            btnChooseImage.TabIndex = 7;
            btnChooseImage.Text = "Choose a Picture";
            btnChooseImage.UseVisualStyleBackColor = true;
            btnChooseImage.Click += btnChooseImage_Click;
            // 
            // picPreview
            // 
            picPreview.BorderStyle = BorderStyle.FixedSingle;
            picPreview.Location = new Point(138, 22);
            picPreview.Name = "picPreview";
            picPreview.Size = new Size(120, 120);
            picPreview.TabIndex = 8;
            picPreview.TabStop = false;
            // 
            // FormAddNewBrick
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 411);
            Controls.Add(picPreview);
            Controls.Add(btnChooseImage);
            Controls.Add(btnCreate);
            Controls.Add(lblWeight);
            Controls.Add(lblColor);
            Controls.Add(lblSerial);
            Controls.Add(txtWeight);
            Controls.Add(txtColor);
            Controls.Add(txtSerial);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "FormAddNewBrick";
            StartPosition = FormStartPosition.CenterParent;
            Text = "MOCbase";
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtSerial;
        private TextBox txtColor;
        private TextBox txtWeight;
        private Label lblSerial;
        private Label lblColor;
        private Label lblWeight;
        private Button btnCreate;
        private Button btnChooseImage;
        private PictureBox picPreview;
    }
}