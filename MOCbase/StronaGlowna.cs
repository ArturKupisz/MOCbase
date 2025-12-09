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

    }
}
