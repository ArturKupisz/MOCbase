using MOCbase.Repositories;
using MOCbase.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOCbase
{
    public partial class FormProjekty : Form
    {
        private readonly SideMenuController sideMenu;
        private ScrollTopController scrollTop;
        public FormProjekty()
        {
            InitializeComponent();
            btnAddNewProject.Tag = "tile-button";

            FormNavigator.SetCurrent(this);
            ThemeManager.ApplyTheme(this);


            sideMenu = new SideMenuController(panelMenu, btnMenu);
            sideMenu.AttachAutoClose(btnProjekty);
            sideMenu.AttachAutoClose(btnMagazyn);
            sideMenu.AttachAutoClose(btnStatystyki);
            sideMenu.AttachAutoClose(btnStronaGlowna);
            sideMenu.AttachAutoClose(btnOptions);
            sideMenu.AttachAutoClose(btnExit);
            sideMenu.AttachAutoClose(btnTop);


            LoadProjects();

        }
        public string FormName => "FormProjekty";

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
        }

        public void LoadProjects()
        {
            var projects = ProjectRepository.GetAll();

            FlowLayoutPanel flow =
                ProjectTileLoader.LoadProjectsInto(this, panelInstrukcja, projects);

            // 🔥 TU PODPINASZ SCROLL TOP
            scrollTop = new ScrollTopController(flow, btnTop);

            ThemeManager.ApplyTheme(this);
        }

        private void RefreshProjects()
        {
            var projects = ProjectRepository.GetAll();
            ProjectTileLoader.LoadProjectsInto(this, panelInstrukcja, projects);
            ThemeManager.ApplyTheme(this);
        }

        private void btnAddNewProject_Click(object sender, EventArgs e)
        {
            var frm = new FormAddProject();
            frm.ProjectCreated += () =>
            {
                LoadProjects();
            };
            frm.ShowDialog();
        }
    }
}
