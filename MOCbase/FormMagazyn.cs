using MOCbase.Models;
using MOCbase.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;
using MOCbase.UI;

namespace MOCbase
{
    public partial class FormMagazyn : Form
    {
        private readonly SideMenuController sideMenu;
        private ScrollTopController scrollTop;
        private FlowLayoutPanel flowBricks;
        public FormMagazyn()
        {
            InitializeComponent();
            FormNavigator.SetCurrent(this);

            sideMenu = new SideMenuController(panelMenu, btnMenu);
            sideMenu.AttachAutoClose(btnProjekty);
            sideMenu.AttachAutoClose(btnMagazyn);
            sideMenu.AttachAutoClose(btnStatystyki);
            sideMenu.AttachAutoClose(btnStronaGlowna);
            sideMenu.AttachAutoClose(btnOptions);
            sideMenu.AttachAutoClose(btnExit);
            sideMenu.AttachAutoClose(btnTop);

            flowBricks = BrickTileLoader.LoadBricksInto(panelInstrukcja);

            scrollTop = new ScrollTopController(flowBricks, btnTop);

            ThemeManager.ApplyTheme(this);

        }

        public string FormName => "FormMagazyn";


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
            DialogResult dialogResult = MessageBox.Show("Czy Napewno chcesz wyłączyć aplikacje?", "", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
            else if (dialogResult == DialogResult.No)
            {
                return;
            }
        }

        public void ReloadBricks()
        {
            BrickTileLoader.LoadBricksInto(panelInstrukcja);
            ThemeManager.ApplyTheme(this);
        }

    }

}
