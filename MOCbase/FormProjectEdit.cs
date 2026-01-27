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
        private Button btnFinishProject;


        public event Action? ProjectUpdated;

        public FormProjectEdit(int projectId)
        {
            InitializeComponent();

            this.projectId = projectId;

            BuildUI();

            project = ProjectRepository.GetProjectById(projectId)
                      ?? throw new Exception("The project does not exist!");

            LoadProjectData();
            ThemeManager.ApplyTheme(this);
        }
        private void BuildUI()
        {
            this.Controls.Clear();
            this.AutoScroll = true;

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

            btnChangeImage = new Button
            {
                Text = "Change picture",
                Left = 20,
                Top = 280,
                Width = 250,
                Height = 35,
                Name = "btnChangeImage"
            };
            btnChangeImage.Click += btnChangeImage_Click;
            Controls.Add(btnChangeImage);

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

            btnAddBrickToProject = new Button
            {
                Text = "Add a brick to the project",
                Left = 20,
                Top = 720,
                Width = 220,
                Height = 35,
                Name = "btnAddBrickToProject"
            };
            btnAddBrickToProject.Click += btnAddBrickToProject_Click;
            Controls.Add(btnAddBrickToProject);

            btnSave = new Button
            {
                Text = "Save the project",
                Left = 280,
                Top = 720,
                Width = 180,
                Height = 35,
                Name = "btnSave"
            };
            btnSave.Click += btnSave_Click;
            Controls.Add(btnSave);

            btnFinishProject = new Button
            {
                Text = "Mark as finished",
                Left = 480,
                Top = 720,
                Width = 220,
                Height = 35,
                Name = "btnFinishProject",
                Enabled = false
            };

            btnFinishProject.Click += BtnFinishProject_Click;
            Controls.Add(btnFinishProject);

        }

        private void LoadProjectData()
        {
            txtName.Text = project.Name;
            txtDesc.Text = project.Description;

            var img = ImageHelper.LoadImageFromPath(project.PicturePath);
            if (img != null) picProject.Image = img;

            LoadBrickList();
            UpdateFinishButtonState();
        }

        private void LoadBrickList()
        {
            panelBricks.Controls.Clear();

            var bricks = ProjectRepository.GetBricksForProject(project.Id);

            foreach (var b in bricks)
            {
                panelBricks.Controls.Add(CreateBrickRow(b));
            }
            UpdateFinishButtonState();
        }

        private Panel CreateBrickRow(ProjectBrick b)
        {
            int warehouseQty = BrickRepository.GetQuantityInInventoryBySerial(b.SerialNumber);

            Color reqColor = GetRequirementColor(
                required: b.Quantity,
                assigned: b.AssignedQty,
                warehouse: warehouseQty
            );

            Panel row = new Panel
            {
                Width = panelBricks.Width - 30,
                Height = 40,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(4),
                Tag = "project-edit-brick"
            };

            Label lblInfo = new Label
            {
                Text = $"SN {b.SerialNumber} | Color: {b.Color} | " +
                       $"Quantity required: {b.Quantity} | " +
                       $"Assigned: {b.AssignedQty} | " +
                       $"Repository: {warehouseQty}",
                Left = 10,
                Top = 10,
                Width = 650,
                ForeColor = reqColor
            };

            Button btnAddQty = new Button
            {
                Text = "Change required",
                Left = 670,
                Top = 5,
                Width = 130,
                Tag = b
            };
            btnAddQty.Click += BtnAddQty_Click;

            Button btnAssign = new Button
            {
                Text = "Assign",
                Left = 810,
                Top = 5,
                Width = 90,
                Tag = b
            };
            btnAssign.Click += BtnAssignQty_Click;

            Button btnUnassign = new Button
            {
                Text = "Subtract",
                Left = 910,
                Top = 5,
                Width = 90,
                Tag = b
            };
            btnUnassign.Click += BtnUnassign_Click;

            Button btnRemove = new Button
            {
                Text = "Delete",
                Left = 1010,
                Top = 5,
                Width = 70,
                Tag = b
            };
            btnRemove.Click += BtnRemoveBrick_Click;

            row.Controls.Add(lblInfo);
            row.Controls.Add(btnAddQty);
            row.Controls.Add(btnAssign);
            row.Controls.Add(btnUnassign);
            row.Controls.Add(btnRemove);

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

        private void BtnAssignQty_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not ProjectBrick b)
                return;

            int max = b.Quantity - b.AssignedQty;
            if (max <= 0)
            {
                MessageBox.Show("All required bricks are already assigned");
                return;
            }

            using var input = new FormInputNumber("Assign quantity", max);
            if (input.ShowDialog() != DialogResult.OK)
                return;

            int qty = input.Value;

            bool ok = ProjectRepository.AssignBrickFromInventory(
                project.Id,
                b.Brick_id,
                qty,
                out string error);

            if (!ok)
            {
                MessageBox.Show(error);
                return;
            }

            LoadBrickList();
        }

        private void BtnUnassign_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not ProjectBrick b)
                return;

            if (b.AssignedQty <= 0)
            {
                MessageBox.Show("No assigned bricks to return.");
                return;
            }

            using var frm = new FormInputNumber(
                "How many bricks should be returned to the warehouse?",
                b.AssignedQty);

            if (frm.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                ProjectRepository.UnassignBrickQty(
                    project.Id,
                    b.Brick_id,
                    frm.Value);

                LoadBrickList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnRemoveBrick_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not ProjectBrick b)
                return;

            string msg = b.AssignedQty > 0
                ? $"This brick has {b.AssignedQty} pieces assigned to it .\n" +
                  "They will be put into storage.\n\nShould I continue?"
                : "Are you sure you want to remove this brick from the project?";

            if (MessageBox.Show(msg, "Remove the brick",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                ProjectRepository.RemoveBrickFromProject(
                    project.Id,
                    b.Brick_id
                );

                LoadBrickList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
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
            if (MessageBox.Show("Save changes?", "", MessageBoxButtons.YesNo)
                != DialogResult.Yes)
                return;

            project.Name = txtName.Text.Trim();
            project.Description = txtDesc.Text.Trim();

            if (!string.IsNullOrWhiteSpace(newImagePath))
                project.PicturePath = SaveImage(newImagePath);

            ProjectRepository.UpdateProject(project);

            MessageBox.Show("Project saved!");

            ProjectUpdated?.Invoke();

            this.Close();
        }

        private void btnAddBrickToProject_Click(object sender, EventArgs e)
        {
            using var frm = new FormAddBrickToProject(project.Id);
            frm.BrickAdded += LoadBrickList;
            frm.ShowDialog();
        }

        private Color GetRequirementColor(int required, int assigned, int warehouse)
        {
            if (required <= 0) return Color.Gray;

            int totalAvailable = assigned + warehouse;
            double ratio = (double)totalAvailable / required;

            if (ratio >= 1.0)
                return Color.LimeGreen;
            if (ratio >= 0.95)
                return Color.Goldenrod;
            return Color.IndianRed;
        }

        private bool IsProjectCompleted()
        {
            var bricks = ProjectRepository.GetBricksForProject(project.Id);

            return bricks.All(b => b.AssignedQty >= b.Quantity);
        }

        private void UpdateFinishButtonState()
        {
            bool completed = IsProjectCompleted();

            btnFinishProject.Enabled = completed && project.Status != "Finished";
        }

        private void BtnFinishProject_Click(object? sender, EventArgs e)
        {
            if (!IsProjectCompleted())
            {
                MessageBox.Show(
                    "The project is not finished yet.\n\n" +
                    "Not all bricks have the required quantity assigned.",
                    "The project cannot be completed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (MessageBox.Show(
                "Are you sure you want to mark the project as completed?",
                "Finish the project",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            project.Status = "Finished";
            ProjectRepository.UpdateProjectStatus(project.Id, "Finished");

            MessageBox.Show("The project has been marked as completed!");

            UpdateFinishButtonState();
            ProjectUpdated?.Invoke();
            this.Close();
        }

    }
}
