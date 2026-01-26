namespace MOCbase
{
    partial class FormMagazyn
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
            label1 = new Label();
            btnAddNewBrick = new Button();
            cmbColorSelect = new ComboBox();
            cmbCategorySelect = new ComboBox();
            txtBoxSearch = new TextBox();
            panelScroll = new Panel();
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
            panelHeader.Controls.Add(label1);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1284, 100);
            panelHeader.TabIndex = 0;
            // 
            // btnTop
            // 
            btnTop.FlatAppearance.BorderSize = 0;
            btnTop.FlatStyle = FlatStyle.Flat;
            btnTop.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
            btnTop.Location = new Point(920, 12);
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
            btnMenu.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 238);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(3, 3);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(50, 50);
            btnMenu.TabIndex = 1;
            btnMenu.Text = "☰";
            btnMenu.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 238);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1284, 100);
            label1.TabIndex = 0;
            label1.Text = "Repository";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // btnAddNewBrick
            // 
            btnAddNewBrick.Location = new Point(761, 27);
            btnAddNewBrick.Name = "btnAddNewBrick";
            btnAddNewBrick.Size = new Size(152, 23);
            btnAddNewBrick.TabIndex = 3;
            btnAddNewBrick.Text = "Add New Brick";
            btnAddNewBrick.UseVisualStyleBackColor = true;
            btnAddNewBrick.Click += btnAddNewBrick_Click;
            // 
            // cmbColorSelect
            // 
            cmbColorSelect.FormattingEnabled = true;
            cmbColorSelect.Location = new Point(584, 27);
            cmbColorSelect.Name = "cmbColorSelect";
            cmbColorSelect.Size = new Size(154, 23);
            cmbColorSelect.TabIndex = 2;
            cmbColorSelect.Text = "Choose Color";
            // 
            // cmbCategorySelect
            // 
            cmbCategorySelect.FormattingEnabled = true;
            cmbCategorySelect.Location = new Point(422, 27);
            cmbCategorySelect.Name = "cmbCategorySelect";
            cmbCategorySelect.Size = new Size(146, 23);
            cmbCategorySelect.TabIndex = 1;
            cmbCategorySelect.Text = "Choose Category";
            // 
            // txtBoxSearch
            // 
            txtBoxSearch.Location = new Point(187, 27);
            txtBoxSearch.Name = "txtBoxSearch";
            txtBoxSearch.PlaceholderText = "Enter Serial Number";
            txtBoxSearch.Size = new Size(210, 23);
            txtBoxSearch.TabIndex = 0;
            // 
            // panelScroll
            // 
            panelScroll.BackColor = SystemColors.ControlLight;
            panelScroll.Controls.Add(panelInstrukcja);
            panelScroll.Controls.Add(btnAddNewBrick);
            panelScroll.Controls.Add(txtBoxSearch);
            panelScroll.Controls.Add(cmbColorSelect);
            panelScroll.Controls.Add(cmbCategorySelect);
            panelScroll.Dock = DockStyle.Fill;
            panelScroll.Location = new Point(0, 100);
            panelScroll.Name = "panelScroll";
            panelScroll.Size = new Size(1284, 661);
            panelScroll.TabIndex = 4;
            // 
            // panelInstrukcja
            // 
            panelInstrukcja.AutoScroll = true;
            panelInstrukcja.BackColor = SystemColors.ScrollBar;
            panelInstrukcja.Location = new Point(96, 95);
            panelInstrukcja.Name = "panelInstrukcja";
            panelInstrukcja.Size = new Size(1088, 495);
            panelInstrukcja.TabIndex = 4;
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
            panelMenu.TabIndex = 5;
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
            // FormMagazyn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1284, 761);
            Controls.Add(panelMenu);
            Controls.Add(panelScroll);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "FormMagazyn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MOCbase";
            panelHeader.ResumeLayout(false);
            panelScroll.ResumeLayout(false);
            panelScroll.PerformLayout();
            panelMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label label1;
        private Button btnMenu;
        private Panel panelScroll;
        private Button btnAddNewBrick;
        private ComboBox cmbColorSelect;
        private ComboBox cmbCategorySelect;
        private TextBox txtBoxSearch;
        private Panel panelMenu;
        private Button btnExit;
        private Button btnStatystyki;
        private Button btnMagazyn;
        private Button btnProjekty;
        private Button btnStronaGlowna;
        private Button btnTop;
        private Button btnOptions;
        private Panel panelInstrukcja;
        private System.Windows.Forms.Timer TimerScroll;
    }
}