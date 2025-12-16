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
    public partial class FormProjectPreview : Form
    {
        private readonly int projectId;
        private Project? projectData;
        public FormProjectPreview(int projectId)
        {
            InitializeComponent();

            this.projectId = projectId;

            LoadProject();
            ThemeManager.ApplyTheme(this);
        }

        private PictureBox picProject;
        private Label lblName;
        private Label lblDescription;
        private Label lblStatus;
        private FlowLayoutPanel flowBricks;

        private void LoadProject()
        {
            projectData = ProjectRepository.GetProjectById(projectId);
            if (projectData == null)
            {
                MessageBox.Show("Nie znaleziono projektu.");
                Close();
                return;
            }

            BuildUI();
            LoadBricks();
        }

        private void BuildUI()
        {
            this.Controls.Clear();

            this.AutoScroll = true;

            picProject = new PictureBox
            {
                Width = 250,
                Height = 250,
                SizeMode = PictureBoxSizeMode.Zoom,
                Top = 20,
                Left = 20
            };

            var img = ImageHelper.LoadImageFromPath(projectData.PicturePath);
            if (img != null) picProject.Image = img;

            lblName = new Label
            {
                Left = 300,
                Top = 30,
                Width = 500,
                Height = 50,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Text = projectData.Name
            };

            lblDescription = new Label
            {
                Left = 300,
                Top = 80,
                Width = 600,
                Height = 100,
                Font = new Font("Segoe UI", 11),
                Text = projectData.Description
            };

            lblStatus = new Label
            {
                Left = 300,
                Top = 210,
                Width = 400,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = projectData.Status == "Finished" ? Color.LimeGreen : Color.Orange,
                Text = "Status: " + (projectData.Status == "Finished" ? "Skończony" : "W trakcie")
            };

            flowBricks = new FlowLayoutPanel
            {
                Left = 20,
                Top = 300,
                Width = this.ClientSize.Width - 40,
                Height = this.ClientSize.Height - 350,
                AutoScroll = true,
                Dock = DockStyle.Bottom,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            Controls.Add(picProject);
            Controls.Add(lblName);
            Controls.Add(lblDescription);
            Controls.Add(lblStatus);
            Controls.Add(flowBricks);
        }

        private void LoadBricks()
        {
            var bricks = ProjectRepository.GetBricksForProject(projectId);

            foreach (var b in bricks)
            {
                flowBricks.Controls.Add(CreateBrickRow(b));
            }
        }

        private Panel CreateBrickRow(ProjectBrick b)
        {
            Panel row = new Panel
            {
                Width = flowBricks.Width - 40,
                Height = 40,
                Margin = new Padding(5),
                BorderStyle = BorderStyle.FixedSingle,
                Tag = "brick-row"
            };

            row.Controls.Add(new Label
            {
                Left = 10,
                Top = 10,
                Width = 100,
                Text = $"SN: {b.SerialNumber}"
            });

            row.Controls.Add(new Label
            {
                Left = 150,
                Top = 10,
                Width = 100,
                Text = $"Kolor: {b.Color}"
            });

            row.Controls.Add(new Label
            {
                Left = 280,
                Top = 10,
                Width = 100,
                Text = $"Waga: {b.Weight} g"
            });

            row.Controls.Add(new Label
            {
                Left = 400,
                Top = 10,
                Width = 200,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Text = $"Ilość Wymagana: {b.Quantity}"
            });

            row.Controls.Add(new Label
            {
                Left = 610,
                Top = 10,
                Width = 250,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Text = $"Ilość Przypisana: {b.AssignedQty}"
            });

            return row;
        }
    }
}
