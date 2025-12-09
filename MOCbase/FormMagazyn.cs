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
using System.Data.SQLite;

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

            var allBricks = BrickRepository.GetAllBricks();
            flowBricks = BrickTileLoader.LoadBricksInto(panelInstrukcja, allBricks);

            scrollTop = new ScrollTopController(flowBricks, btnTop);

            ThemeManager.ApplyTheme(this);

            LoadCategories();
            LoadColors();
            ApplyFilters();

            txtBoxSearch.TextChanged += (s, e) => ApplyFilters();
            cmbCategorySelect.SelectedIndexChanged += (s, e) => ApplyFilters();
            cmbColorSelect.SelectedIndexChanged += (s, e) => ApplyFilters();

        }

        public string FormName => "FormMagazyn";


        public void ReloadBricks()
        {
            var bricks = BrickRepository.GetAllBricks();

            flowBricks = BrickTileLoader.LoadBricksInto(panelInstrukcja, bricks);

            ThemeManager.ApplyTheme(this);
        }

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
        }
        private void btnAddNewBrick_Click(object sender, EventArgs e)
        {
            FormAddNewBrick frm = new FormAddNewBrick();

            frm.BrickCreated += () =>
            {
                ReloadBricks();
            };

            frm.ShowDialog();
        }

        // Dalej są filtry

        private void LoadCategories()
        {
            cmbCategorySelect.Items.Clear();
            cmbCategorySelect.Items.Add("Wszystkie");
            cmbCategorySelect.Items.Add("Custom");

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand("SELECT Category_id, CategoryName FROM Category", conn);
            using var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                cmbCategorySelect.Items.Add(new ComboBoxItem
                {
                    Text = rd.GetString(1),
                    Value = rd.GetInt32(0)
                });
            }

            cmbCategorySelect.SelectedIndex = 0;
        }

        private void LoadColors()
        {
            cmbColorSelect.Items.Clear();
            cmbColorSelect.Items.Add("Wszystkie");

            using var conn = Database.GetConnection();
            conn.Open();

            using var cmd = new SQLiteCommand("SELECT DISTINCT Color FROM Bricks ORDER BY Color", conn);
            using var rd = cmd.ExecuteReader();

            while (rd.Read())
            {
                cmbColorSelect.Items.Add(rd.GetString(0));
            }

            cmbColorSelect.SelectedIndex = 0;
        }

        private class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }
            public override string ToString() => Text;
        }

        private void ApplyFilters()
        {
            string serial = txtBoxSearch.Text.Trim();

            int? categoryId = null;
            if (cmbCategorySelect.SelectedIndex > 0)
                categoryId = ((ComboBoxItem)cmbCategorySelect.SelectedItem).Value;

            string? color = null;
            if (cmbColorSelect.SelectedIndex > 0)
                color = cmbColorSelect.SelectedItem.ToString();

            var bricks = BrickRepository.GetBricksFiltered(serial, categoryId, color);

            flowBricks = BrickTileLoader.LoadBricksInto(panelInstrukcja, bricks);

            ThemeManager.ApplyTheme(this);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }

}
