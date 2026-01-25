using MOCbase.Repositories;

namespace MOCbase
{
    public partial class StronaGlowna : Form
    {
        private readonly SideMenuController sideMenu;
        private ScrollTopController scrollTop;
        public StronaGlowna()
        {
            InitializeComponent();
            FormNavigator.SetCurrent(this);
            ThemeManager.ApplyTheme(this);

            sideMenu = new SideMenuController(panelMenu, btnMenu);
            sideMenu.AttachAutoClose(buttonProjekty);
            sideMenu.AttachAutoClose(buttonMagazyn);
            sideMenu.AttachAutoClose(buttonStatystyki);
            sideMenu.AttachAutoClose(btnProjekty);
            sideMenu.AttachAutoClose(btnMagazyn);
            sideMenu.AttachAutoClose(btnStatystyki);
            sideMenu.AttachAutoClose(btnStronaGlowna);
            sideMenu.AttachAutoClose(btnOptions);
            sideMenu.AttachAutoClose(btnExit);
            sideMenu.AttachAutoClose(btnTop);

            scrollTop = new ScrollTopController(panelScroll, btnTop);
            LoadDashboardStats();

        }

        public string FormName => "StronaGlowna";


        private void btnProjekty_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<FormProjekty>(this);
        }
        private void btnKolekcja_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<FormMagazyn>(this);
        }

        private void btnStatystyki_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<FormStatystyki>(this);
        }

        private void btnStronaGlowna_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<StronaGlowna>(this);
        }

        private void btnOptions_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<FormOpcje>(this, asPopup: true);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to close the app?", "", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
            else if (dialogResult == DialogResult.No)
            {
                return;
            }
        }

        private void LoadDashboardStats()
        {
            //WYCZYŚĆ PANELE
            panelStat1.Controls.Clear();
            panelStat2.Controls.Clear();
            panelStat3.Controls.Clear();

            //MAGAZYN
            panelStat1.Controls.Add(
                CreateStatLabel("REPOSITORY", 10, 12, true)
            );

            panelStat1.Controls.Add(
                CreateStatLabel(
                    StatisticsRepository.GetTotalBricksInWarehouse().ToString(),
                    60,
                    26,
                    true
                )
            );

            panelStat1.Controls.Add(
                CreateStatLabel("Bricks in repository", 95, 10)
            );

            panelStat1.Controls.Add(
                CreateStatLabel(
                    StatisticsRepository.GetDifferentBrickTypes().ToString(),
                    140,
                    18,
                    true
                )
            );

            panelStat1.Controls.Add(
                CreateStatLabel("Types of bricks", 180, 10)
            );

            //PROJEKTY
            panelStat2.Controls.Add(
                CreateStatLabel("PROJECTS", 10, 12, true)
            );

            panelStat2.Controls.Add(
                CreateStatLabel(
                    StatisticsRepository.GetTotalProjects().ToString(),
                    60,
                    26,
                    true
                )
            );

            panelStat2.Controls.Add(
                CreateStatLabel("All Projects", 95, 10)
            );

            panelStat2.Controls.Add(
                CreateStatLabel(
                    StatisticsRepository.GetFinishedProjects().ToString(),
                    140,
                    18,
                    true
                )
            );

            panelStat2.Controls.Add(
                CreateStatLabel("Finished Projects", 180, 10)
            );

            //PRZYPISANIA
            panelStat3.Controls.Add(
                CreateStatLabel("ASSIGNMENTS", 10, 12, true)
            );

            panelStat3.Controls.Add(
                CreateStatLabel(
                    StatisticsRepository.GetTotalAssignedBricks().ToString(),
                    60,
                    26,
                    true
                )
            );

            panelStat3.Controls.Add(
                CreateStatLabel("Assigned Bricks", 110, 10)
            );

            //THEME
            ThemeManager.ApplyTheme(this);
        }

        private Label CreateStatLabel(
        string text,
        int top,
        int fontSize,
        bool bold = false)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                Width = 260,
                Height = 60,
                Top = top,
                Left = 10,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font(
                    "Segoe UI",
                    fontSize,
                    bold ? FontStyle.Bold : FontStyle.Regular
                )
            };
        }


        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadDashboardStats();
        }

    }
}
