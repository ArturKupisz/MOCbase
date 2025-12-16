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

namespace MOCbase
{
    public partial class FormProjectEdit : Form
    {
        private Project project;
        private string? newImagePath = null;

        private TextBox txtName;
        private TextBox txtDesc;
        private PictureBox picProject;
        private FlowLayoutPanel panelBricks;
        private Button btnChangeImage;
        private Button btnAddBrickToProject;
        private Button btnSave;
        private int projectId;

        public event Action? ProjectUpdated;

        public FormProjectEdit(int projectId)
        {
            InitializeComponent();

            this.projectId = projectId;

            BuildUI();

            project = ProjectRepository.GetProjectById(projectId)
                      ?? throw new Exception("Projekt nie istnieje!");

            LoadProjectData();
            ThemeManager.ApplyTheme(this);
        }
        private void BuildUI()
        {
            this.Controls.Clear();
            this.AutoScroll = true;

            // NAME
            txtName = new TextBox
            {
                Left = 300,
                Top = 30,
                Width = 400,
                Height = 35,
                Font = new Font("Segoe UI", 14),
                Name = "txtName"
            };
            Controls.Add(txtName);

            // DESCRIPTION
            txtDesc = new TextBox
            {
                Left = 300,
                Top = 90,
                Width = 500,
                Height = 120,
                Multiline = true,
                Font = new Font("Segoe UI", 11),
                Name = "txtDesc"
            };
            Controls.Add(txtDesc);

            // PROJECT IMAGE
            picProject = new PictureBox
            {
                Width = 250,
                Height = 250,
                Left = 20,
                Top = 20,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                Name = "picProject"
            };
            Controls.Add(picProject);

            // CHANGE IMAGE BUTTON
            btnChangeImage = new Button
            {
                Text = "Zmień zdjęcie",
                Left = 20,
                Top = 280,
                Width = 250,
                Height = 35,
                Name = "btnChangeImage"
            };
            btnChangeImage.Click += btnChangeImage_Click;
            Controls.Add(btnChangeImage);

            // FLOW PANEL – LISTA KLOCKÓW
            panelBricks = new FlowLayoutPanel
            {
                Left = 20,
                Top = 350,
                Width = this.ClientSize.Width - 40,
                Height = 350,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Name = "panelBricks"
            };
            Controls.Add(panelBricks);

            // ADD BRICK TO PROJECT
            btnAddBrickToProject = new Button
            {
                Text = "Dodaj klocek do projektu",
                Left = 20,
                Top = 720,
                Width = 220,
                Height = 35,
                Name = "btnAddBrickToProject"
            };
            btnAddBrickToProject.Click += btnAddBrickToProject_Click;
            Controls.Add(btnAddBrickToProject);

            // SAVE
            btnSave = new Button
            {
                Text = "Zapisz projekt",
                Left = 280,
                Top = 720,
                Width = 180,
                Height = 35,
                Name = "btnSave"
            };
            btnSave.Click += btnSave_Click;
            Controls.Add(btnSave);
        }

        private void LoadProjectData()
        {
            txtName.Text = project.Name;
            txtDesc.Text = project.Description;

            var img = ImageHelper.LoadImageFromPath(project.PicturePath);
            if (img != null) picProject.Image = img;

            LoadBrickList();
        }

        private void LoadBrickList()
        {
            panelBricks.Controls.Clear();

            var bricks = ProjectRepository.GetBricksForProject(project.Id);

            foreach (var b in bricks)
            {
                panelBricks.Controls.Add(CreateBrickRow(b));
            }
        }

        private Panel CreateBrickRow(ProjectBrick b)
        {
            Panel row = new Panel
            {
                Width = panelBricks.Width - 30,
                Height = 40,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(4),
                Tag = "project-edit-brick"
            };

            row.Controls.Add(new Label
            {
                Text = $"SN {b.SerialNumber} | Kolor: {b.Color} | Ilość Wymagana: {b.Quantity} | Ilość przypisana:",
                Left = 10,
                Top = 10,
                Width = 590
            });

            Button btnAddQty = new Button
            {
                Text = "Dodaj ilość",
                Left = 600,
                Top = 5,
                Width = 120,
                Tag = b
            };
            btnAddQty.Click += BtnAddQty_Click;

            row.Controls.Add(btnAddQty);

            return row;
        }

        private void BtnAddQty_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is ProjectBrick b)
            {
                using var frm = new FormAssignQtyToProjectBrick(b, project.Id);
                frm.QtyAssigned += LoadBrickList;
                frm.ShowDialog();
            }
        }

        private void btnChangeImage_Click(object sender, EventArgs e)
        {
            using OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Pliki graficzne|*.jpg;*.jpeg;*.png;*.bmp";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                newImagePath = ofd.FileName;
                picProject.Image = Image.FromFile(newImagePath);
            }
        }

        private string SaveImage(string sourcePath)
        {
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProjectImages");

            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            string ext = Path.GetExtension(sourcePath);
            string filename = $"project_{project.Id}{ext}";
            string dest = Path.Combine(dir, filename);

            File.Copy(sourcePath, dest, true);

            return Path.Combine("ProjectImages", filename);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Zapisać zmiany?", "", MessageBoxButtons.YesNo)
                != DialogResult.Yes)
                return;

            project.Name = txtName.Text.Trim();
            project.Description = txtDesc.Text.Trim();

            if (!string.IsNullOrWhiteSpace(newImagePath))
                project.PicturePath = SaveImage(newImagePath);

            ProjectRepository.UpdateProject(project);

            MessageBox.Show("Projekt zapisany!");

            ProjectUpdated?.Invoke();   // ⬅⬅⬅ TU wysyłamy sygnał do FormProjekty

            this.Close();
        }

        private void btnAddBrickToProject_Click(object sender, EventArgs e)
        {
            using var frm = new FormAddBrickToProject(project.Id);
            frm.BrickAdded += LoadBrickList;
            frm.ShowDialog();
        }
    }
}
