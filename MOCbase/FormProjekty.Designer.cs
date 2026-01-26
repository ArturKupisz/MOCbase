namespace MOCbase
{
    partial class FormProjekty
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
            components = new System.ComponentModel.Container();
            panelHeader = new Panel();
            btnTop = new Button();
            btnMenu = new Button();
            label2 = new Label();
            panelScroll = new Panel();
            btnAddNewProject = new Button();
            panelInstrukcja = new Panel();
            panelMenu = new Panel();
            btnOptions = new Button();
            btnExit = new Button();
            btnStatystyki = new Button();
            btnMagazyn = new Button();
            btnProjekty = new Button();
            btnStronaGlowna = new Button();
            TimerScroll = new System.Windows.Forms.Timer(components);
            panelHeader.SuspendLayout();
            panelScroll.SuspendLayout();
            panelMenu.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = SystemColors.MenuHighlight;
            panelHeader.Controls.Add(btnTop);
            panelHeader.Controls.Add(btnMenu);
            panelHeader.Controls.Add(label2);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1284, 126);
            panelHeader.TabIndex = 0;
            // 
            // btnTop
            // 
            btnTop.FlatAppearance.BorderSize = 0;
            btnTop.FlatStyle = FlatStyle.Flat;
            btnTop.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
            btnTop.Location = new Point(1084, 28);
            btnTop.Name = "btnTop";
            btnTop.Size = new Size(100, 65);
            btnTop.TabIndex = 2;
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
            btnMenu.TabIndex = 1;
            btnMenu.Text = "☰";
            btnMenu.UseVisualStyleBackColor = false;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(1284, 126);
            label2.TabIndex = 0;
            label2.Text = "Projects";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelScroll
            // 
            panelScroll.Controls.Add(btnAddNewProject);
            panelScroll.Controls.Add(panelInstrukcja);
            panelScroll.Dock = DockStyle.Fill;
            panelScroll.Location = new Point(0, 126);
            panelScroll.Name = "panelScroll";
            panelScroll.Size = new Size(1284, 635);
            panelScroll.TabIndex = 1;
            // 
            // btnAddNewProject
            // 
            btnAddNewProject.Location = new Point(638, 31);
            btnAddNewProject.Name = "btnAddNewProject";
            btnAddNewProject.Size = new Size(172, 23);
            btnAddNewProject.TabIndex = 1;
            btnAddNewProject.Text = "Add New Project";
            btnAddNewProject.UseVisualStyleBackColor = true;
            btnAddNewProject.Click += btnAddNewProject_Click;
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
            panelMenu.Controls.Add(btnOptions);
            panelMenu.Controls.Add(btnExit);
            panelMenu.Controls.Add(btnStatystyki);
            panelMenu.Controls.Add(btnMagazyn);
            panelMenu.Controls.Add(btnProjekty);
            panelMenu.Controls.Add(btnStronaGlowna);
            panelMenu.Location = new Point(-200, 59);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(143, 211);
            panelMenu.TabIndex = 2;
            // 
            // btnOptions
            // 
            btnOptions.Dock = DockStyle.Top;
            btnOptions.Location = new Point(0, 170);
            btnOptions.Name = "btnOptions";
            btnOptions.Size = new Size(143, 34);
            btnOptions.TabIndex = 5;
            btnOptions.Text = "Options";
            btnOptions.UseVisualStyleBackColor = true;
            btnOptions.Click += btnOptions_Click;
            // 
            // btnExit
            // 
            btnExit.Dock = DockStyle.Top;
            btnExit.Location = new Point(0, 136);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(143, 34);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnStatystyki
            // 
            btnStatystyki.Dock = DockStyle.Top;
            btnStatystyki.Location = new Point(0, 102);
            btnStatystyki.Name = "btnStatystyki";
            btnStatystyki.Size = new Size(143, 34);
            btnStatystyki.TabIndex = 3;
            btnStatystyki.Text = "Statistics";
            btnStatystyki.UseVisualStyleBackColor = true;
            btnStatystyki.Click += btnStatystyki_Click;
            // 
            // btnMagazyn
            // 
            btnMagazyn.Dock = DockStyle.Top;
            btnMagazyn.Location = new Point(0, 68);
            btnMagazyn.Name = "btnMagazyn";
            btnMagazyn.Size = new Size(143, 34);
            btnMagazyn.TabIndex = 2;
            btnMagazyn.Text = "Repository";
            btnMagazyn.UseVisualStyleBackColor = true;
            btnMagazyn.Click += btnKolekcja_Click;
            // 
            // btnProjekty
            // 
            btnProjekty.Dock = DockStyle.Top;
            btnProjekty.Location = new Point(0, 34);
            btnProjekty.Name = "btnProjekty";
            btnProjekty.Size = new Size(143, 34);
            btnProjekty.TabIndex = 1;
            btnProjekty.Text = "Projects";
            btnProjekty.UseVisualStyleBackColor = true;
            btnProjekty.Click += btnProjekty_Click;
            // 
            // btnStronaGlowna
            // 
            btnStronaGlowna.Dock = DockStyle.Top;
            btnStronaGlowna.Location = new Point(0, 0);
            btnStronaGlowna.Name = "btnStronaGlowna";
            btnStronaGlowna.Size = new Size(143, 34);
            btnStronaGlowna.TabIndex = 0;
            btnStronaGlowna.Text = "Home Page";
            btnStronaGlowna.UseVisualStyleBackColor = true;
            btnStronaGlowna.Click += btnStronaGlowna_Click;
            // 
            // FormProjekty
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1284, 761);
            Controls.Add(panelMenu);
            Controls.Add(panelScroll);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "FormProjekty";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MOCbase";
            panelHeader.ResumeLayout(false);
            panelScroll.ResumeLayout(false);
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Panel panelScroll;
        private Button btnMenu;
        private Panel panelMenu;
        private Button btnOptions;
        private Button btnExit;
        private Button btnStatystyki;
        private Button btnMagazyn;
        private Button btnProjekty;
        private Button btnStronaGlowna;
        private Button btnTop;
        private Panel panelInstrukcja;
        private Label label2;
        private Button btnAddNewProject;
        private System.Windows.Forms.Timer TimerScroll;
    }
}