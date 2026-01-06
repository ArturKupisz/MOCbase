namespace MOCbase
{
    partial class FormStatystyki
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
            panelHeader = new Panel();
            label2 = new Label();
            btnTop = new Button();
            btnMenu = new Button();
            panelScroll = new Panel();
            panelInstrukcja = new Panel();
            panelMenu = new Panel();
            btnOptions = new Button();
            btnExit = new Button();
            buttonStatystyki = new Button();
            buttonMagazyn = new Button();
            buttonProjekty = new Button();
            btnStronaGlowna = new Button();
            panelHeader.SuspendLayout();
            panelScroll.SuspendLayout();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = SystemColors.MenuHighlight;
            panelHeader.Controls.Add(panelMenu);
            panelHeader.Controls.Add(btnMenu);
            panelHeader.Controls.Add(btnTop);
            panelHeader.Controls.Add(label2);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1284, 126);
            panelHeader.TabIndex = 4;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(1284, 126);
            label2.TabIndex = 3;
            label2.Text = "Statistics";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTop
            // 
            btnTop.FlatAppearance.BorderSize = 0;
            btnTop.FlatStyle = FlatStyle.Flat;
            btnTop.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
            btnTop.Location = new Point(1095, 30);
            btnTop.Name = "btnTop";
            btnTop.Size = new Size(100, 65);
            btnTop.TabIndex = 4;
            btnTop.Text = "^";
            btnTop.UseVisualStyleBackColor = true;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = SystemColors.GrayText;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(3, 3);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(50, 50);
            btnMenu.TabIndex = 5;
            btnMenu.Text = "☰";
            btnMenu.UseVisualStyleBackColor = false;
            // 
            // panelScroll
            // 
            panelScroll.Controls.Add(panelInstrukcja);
            panelScroll.Dock = DockStyle.Fill;
            panelScroll.Location = new Point(0, 126);
            panelScroll.Name = "panelScroll";
            panelScroll.Size = new Size(1284, 635);
            panelScroll.TabIndex = 5;
            // 
            // panelInstrukcja
            // 
            panelInstrukcja.BackColor = SystemColors.ScrollBar;
            panelInstrukcja.Location = new Point(96, 95);
            panelInstrukcja.Name = "panelInstrukcja";
            panelInstrukcja.Size = new Size(1088, 495);
            panelInstrukcja.TabIndex = 0;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.LightGray;
            panelMenu.BorderStyle = BorderStyle.FixedSingle;
            panelMenu.Controls.Add(btnOptions);
            panelMenu.Controls.Add(btnExit);
            panelMenu.Controls.Add(buttonStatystyki);
            panelMenu.Controls.Add(buttonMagazyn);
            panelMenu.Controls.Add(buttonProjekty);
            panelMenu.Controls.Add(btnStronaGlowna);
            panelMenu.Location = new Point(-200, 59);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(143, 211);
            panelMenu.TabIndex = 6;
            // 
            // btnOptions
            // 
            btnOptions.Dock = DockStyle.Top;
            btnOptions.Location = new Point(0, 170);
            btnOptions.Name = "btnOptions";
            btnOptions.Size = new Size(141, 34);
            btnOptions.TabIndex = 4;
            btnOptions.Text = "Options";
            btnOptions.UseVisualStyleBackColor = true;
            // 
            // btnExit
            // 
            btnExit.Dock = DockStyle.Top;
            btnExit.Location = new Point(0, 136);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(141, 34);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            // 
            // buttonStatystyki
            // 
            buttonStatystyki.Dock = DockStyle.Top;
            buttonStatystyki.Location = new Point(0, 102);
            buttonStatystyki.Name = "buttonStatystyki";
            buttonStatystyki.Size = new Size(141, 34);
            buttonStatystyki.TabIndex = 3;
            buttonStatystyki.Text = "Statistics";
            buttonStatystyki.UseVisualStyleBackColor = true;
            // 
            // buttonMagazyn
            // 
            buttonMagazyn.Dock = DockStyle.Top;
            buttonMagazyn.Location = new Point(0, 68);
            buttonMagazyn.Name = "buttonMagazyn";
            buttonMagazyn.Size = new Size(141, 34);
            buttonMagazyn.TabIndex = 2;
            buttonMagazyn.Text = "Repository";
            buttonMagazyn.UseVisualStyleBackColor = true;
            // 
            // buttonProjekty
            // 
            buttonProjekty.Dock = DockStyle.Top;
            buttonProjekty.Location = new Point(0, 34);
            buttonProjekty.Name = "buttonProjekty";
            buttonProjekty.Size = new Size(141, 34);
            buttonProjekty.TabIndex = 1;
            buttonProjekty.Text = "Projects";
            buttonProjekty.UseVisualStyleBackColor = true;
            // 
            // btnStronaGlowna
            // 
            btnStronaGlowna.Dock = DockStyle.Top;
            btnStronaGlowna.Location = new Point(0, 0);
            btnStronaGlowna.Name = "btnStronaGlowna";
            btnStronaGlowna.Size = new Size(141, 34);
            btnStronaGlowna.TabIndex = 0;
            btnStronaGlowna.Text = "Home Page";
            btnStronaGlowna.UseVisualStyleBackColor = true;
            // 
            // FormStatystyki
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1284, 761);
            Controls.Add(panelScroll);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "FormStatystyki";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MOCbase";
            panelHeader.ResumeLayout(false);
            panelScroll.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel panelHeader;
        private Label label2;
        private Button btnTop;
        private Button btnMenu;
        private Panel panelScroll;
        private Panel panelInstrukcja;
        private Panel panelMenu;
        private Button btnOptions;
        private Button btnExit;
        private Button buttonStatystyki;
        private Button buttonMagazyn;
        private Button buttonProjekty;
        private Button btnStronaGlowna;
    }
}