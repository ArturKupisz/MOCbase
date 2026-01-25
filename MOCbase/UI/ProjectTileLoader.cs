using MOCbase.Models;
using MOCbase.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase.UI
{
    public static class ProjectTileLoader
    {
        public static FlowLayoutPanel LoadProjectsInto(FormProjekty parentForm, Panel container, List<Project> projects)
        {
            container.Controls.Clear();

            FlowLayoutPanel flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(10),
                Width = container.Width - 20,
                Height = container.Height - 20,
            };

            container.Controls.Add(flow);

            foreach (var p in projects)
                flow.Controls.Add(CreateProjectTile(parentForm, p));

            return flow;
        }

        private static Panel CreateProjectTile(FormProjekty parentForm, Project p)
        {
            Panel tile = new Panel
            {
                Height = 180,
                Width = 1020,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(6),
                Tag = "project-tile",
                Name = "projectTile"
            };

            PictureBox pic = new PictureBox
            {
                Width = 130,
                Height = 130,
                Left = 10,
                Top = 15,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            var img = ImageHelper.LoadImageFromPath(p.PicturePath);
            if (img != null)
                pic.Image = img;

            tile.Controls.Add(pic);

            tile.Controls.Add(new Label
            {
                Text = p.Name,
                Left = 150,
                Top = 10,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Width = 300
            });

            tile.Controls.Add(new Label
            {
                Text = p.Description,
                Left = 150,
                Top = 40,
                Width = 400
            });

            Label lblStatus = new Label
            {
                Text = p.Status == "Finished" ? "Finished" : "In Progress",
                ForeColor = p.Status == "Finished" ? Color.LimeGreen : Color.Orange,
                Left = 150,
                Top = 70,
                Width = 200
            };
            tile.Controls.Add(lblStatus);

            Button btnOpen = new Button
            {
                Text = "Open project",
                Left = 550,
                Top = 25,
                Width = 150,
                Height = 30
            };
            btnOpen.Click += (s, e) =>
            {
                FormProjectPreview preview = new FormProjectPreview(p.Id);
                preview.Show();
            };
            tile.Controls.Add(btnOpen);

            if (p.Status != "Finished")
            {
                Button btnEdit = new Button
                {
                    Text = "Edit",
                    Left = 550,
                    Top = 65,
                    Width = 150,
                    Height = 30,
                    Name = "btnEditProject"
                };

                btnEdit.Click += (s, e) =>
                {
                    var frm = new FormProjectEdit(p.Id);
                    frm.ProjectUpdated += () =>
                    {
                        // ODSWIEZAMY LISTE PROJEKTÓW
                        parentForm.Invoke(new Action(() =>
                        {
                            parentForm.LoadProjects();
                        }));
                    };
                    frm.ShowDialog();
                };

                tile.Controls.Add(btnEdit);
            }
            Button btnDelete = new Button
            {
                Text = "Delete",
                Left = 550,
                Top = 105,
                Width = 150,
                Height = 30,
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnDelete.Click += (s, e) =>
            {
                var confirm = MessageBox.Show(
                    $"Are you sure you want to delete the project:\n\n{p.Name}?\n\n" +
                    "All assigned blocks will be returned to the warehouse.",
                    "Delete the project",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm != DialogResult.Yes)
                    return;

                try
                {
                    ProjectRepository.DeleteProject(p.Id);

                    parentForm.Invoke(new Action(() =>
                    {
                        parentForm.LoadProjects();
                    }));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            };

            tile.Controls.Add(btnDelete);


            return tile;
        }

    }
}
