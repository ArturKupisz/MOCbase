namespace MOCbase
{
    partial class StronaGlowna
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelHeader = new Panel();
            btnTop = new Button();
            btnMenu = new Button();
            lblTitle = new Label();
            panelMenu = new Panel();
            btnOptions = new Button();
            btnExit = new Button();
            buttonStatystyki = new Button();
            buttonMagazyn = new Button();
            buttonProjekty = new Button();
            btnStronaGlowna = new Button();
            panelScroll = new Panel();
            panelInstrukcja = new Panel();
            panelStat4 = new Panel();
            panelStat3 = new Panel();
            panelStat2 = new Panel();
            panelStat1 = new Panel();
            btnStatystyki = new Button();
            btnMagazyn = new Button();
            btnProjekty = new Button();
            TimerScroll = new System.Windows.Forms.Timer(components);
            panelHeader.SuspendLayout();
            panelMenu.SuspendLayout();
            panelScroll.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = SystemColors.MenuHighlight;
            panelHeader.Controls.Add(btnTop);
            panelHeader.Controls.Add(btnMenu);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1284, 100);
            panelHeader.TabIndex = 0;
            // 
            // btnTop
            // 
            btnTop.BackgroundImageLayout = ImageLayout.None;
            btnTop.Cursor = Cursors.Hand;
            btnTop.FlatAppearance.BorderSize = 0;
            btnTop.FlatStyle = FlatStyle.Flat;
            btnTop.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnTop.Location = new Point(1012, 12);
            btnTop.Name = "btnTop";
            btnTop.Size = new Size(100, 65);
            btnTop.TabIndex = 2;
            btnTop.Text = "^";
            btnTop.UseVisualStyleBackColor = true;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = SystemColors.GrayText;
            btnMenu.Cursor = Cursors.Hand;
            btnMenu.FlatAppearance.BorderColor = Color.DimGray;
            btnMenu.FlatAppearance.BorderSize = 2;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(3, 3);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(53, 50);
            btnMenu.TabIndex = 1;
            btnMenu.Text = "☰";
            btnMenu.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 238);
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1284, 100);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "MOCbase";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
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
            panelMenu.TabIndex = 1;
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
            btnOptions.Click += btnOptions_Click;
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
            btnExit.Click += btnExit_Click;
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
            buttonStatystyki.Click += btnStatystyki_Click;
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
            buttonMagazyn.Click += btnKolekcja_Click;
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
            buttonProjekty.Click += btnProjekty_Click;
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
            btnStronaGlowna.Click += btnStronaGlowna_Click;
            // 
            // panelScroll
            // 
            panelScroll.AutoScroll = true;
            panelScroll.BackColor = SystemColors.ControlLight;
            panelScroll.Controls.Add(panelInstrukcja);
            panelScroll.Controls.Add(panelStat4);
            panelScroll.Controls.Add(panelStat3);
            panelScroll.Controls.Add(panelStat2);
            panelScroll.Controls.Add(panelStat1);
            panelScroll.Controls.Add(btnStatystyki);
            panelScroll.Controls.Add(btnMagazyn);
            panelScroll.Controls.Add(btnProjekty);
            panelScroll.Dock = DockStyle.Fill;
            panelScroll.Location = new Point(0, 100);
            panelScroll.Name = "panelScroll";
            panelScroll.Size = new Size(1284, 661);
            panelScroll.TabIndex = 1;
            // 
            // panelInstrukcja
            // 
            panelInstrukcja.BackColor = SystemColors.ScrollBar;
            panelInstrukcja.Location = new Point(79, 607);
            panelInstrukcja.Name = "panelInstrukcja";
            panelInstrukcja.Size = new Size(1120, 815);
            panelInstrukcja.TabIndex = 7;
            // 
            // panelStat4
            // 
            panelStat4.BackColor = Color.LightSeaGreen;
            panelStat4.Location = new Point(949, 97);
            panelStat4.Name = "panelStat4";
            panelStat4.Size = new Size(250, 407);
            panelStat4.TabIndex = 6;
            // 
            // panelStat3
            // 
            panelStat3.BackColor = Color.YellowGreen;
            panelStat3.Location = new Point(659, 97);
            panelStat3.Name = "panelStat3";
            panelStat3.Size = new Size(250, 407);
            panelStat3.TabIndex = 5;
            // 
            // panelStat2
            // 
            panelStat2.BackColor = Color.Goldenrod;
            panelStat2.Location = new Point(371, 97);
            panelStat2.Name = "panelStat2";
            panelStat2.Size = new Size(250, 407);
            panelStat2.TabIndex = 4;
            // 
            // panelStat1
            // 
            panelStat1.BackColor = Color.SandyBrown;
            panelStat1.Location = new Point(79, 97);
            panelStat1.Name = "panelStat1";
            panelStat1.Size = new Size(250, 407);
            panelStat1.TabIndex = 3;
            // 
            // btnStatystyki
            // 
            btnStatystyki.BackColor = Color.ForestGreen;
            btnStatystyki.Cursor = Cursors.Hand;
            btnStatystyki.FlatAppearance.BorderSize = 0;
            btnStatystyki.FlatStyle = FlatStyle.Flat;
            btnStatystyki.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnStatystyki.Location = new Point(760, 30);
            btnStatystyki.Name = "btnStatystyki";
            btnStatystyki.Size = new Size(162, 50);
            btnStatystyki.TabIndex = 2;
            btnStatystyki.Text = "Statistics";
            btnStatystyki.UseVisualStyleBackColor = false;
            btnStatystyki.Click += btnStatystyki_Click;
            // 
            // btnMagazyn
            // 
            btnMagazyn.BackColor = Color.ForestGreen;
            btnMagazyn.Cursor = Cursors.Hand;
            btnMagazyn.FlatAppearance.BorderSize = 0;
            btnMagazyn.FlatStyle = FlatStyle.Flat;
            btnMagazyn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnMagazyn.Location = new Point(560, 30);
            btnMagazyn.Name = "btnMagazyn";
            btnMagazyn.Size = new Size(160, 50);
            btnMagazyn.TabIndex = 1;
            btnMagazyn.Text = "Repository";
            btnMagazyn.UseVisualStyleBackColor = false;
            btnMagazyn.Click += btnKolekcja_Click;
            // 
            // btnProjekty
            // 
            btnProjekty.BackColor = Color.ForestGreen;
            btnProjekty.Cursor = Cursors.Hand;
            btnProjekty.FlatAppearance.BorderSize = 0;
            btnProjekty.FlatStyle = FlatStyle.Flat;
            btnProjekty.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnProjekty.Location = new Point(360, 30);
            btnProjekty.Name = "btnProjekty";
            btnProjekty.Size = new Size(160, 50);
            btnProjekty.TabIndex = 0;
            btnProjekty.Text = "Projects";
            btnProjekty.UseVisualStyleBackColor = false;
            btnProjekty.Click += btnProjekty_Click;
            // 
            // StronaGlowna
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1284, 761);
            Controls.Add(panelMenu);
            Controls.Add(panelScroll);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            MaximizeBox = false;
            Name = "StronaGlowna";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MOCbase";
            panelHeader.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            panelScroll.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelScroll;
        private Button btnProjekty;
        private Button btnStatystyki;
        private Button btnMagazyn;
        private Panel panelStat4;
        private Panel panelStat3;
        private Panel panelStat2;
        private Panel panelStat1;
        private Panel panelInstrukcja;
        private Button btnMenu;
        private Panel panelMenu;
        private Button btnExit;
        private Button buttonStatystyki;
        private Button buttonMagazyn;
        private Button buttonProjekty;
        private Button btnStronaGlowna;
        private Button btnTop;
        private Button btnOptions;
        private System.Windows.Forms.Timer TimerScroll;
    }
}
