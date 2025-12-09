using MOCbase.Models;
using MOCbase.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase.UI
{
    public static class BrickTileLoader
    {
        public static FlowLayoutPanel LoadBricksInto(Panel container, List<Brick> bricks)
        {
            container.Controls.Clear();

            FlowLayoutPanel flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                Padding = new Padding(10)
            };

            container.Controls.Add(flow);
            flow.BringToFront();

            foreach (var brick in bricks)
                flow.Controls.Add(CreateBrickTile(brick));

            return flow;
        }

        private static Panel CreateBrickTile(Brick brick)
        {
            Panel tile = new Panel
            {
                Width = 320,
                Height = 160,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(8),
                Name = "brickTile",
                Tag = "brick-tile"
            };

            PictureBox pic = new PictureBox
            {
                Width = 100,
                Height = 100,
                Left = 10,
                Top = 15,
                SizeMode = PictureBoxSizeMode.Zoom,
                Name = "brickPicture"
            };

            var img = ImageHelper.LoadImageFromPath(brick.PicturePath);
            if (img != null)
                pic.Image = img;

            tile.Controls.Add(pic);

            int x = 120;

            tile.Controls.Add(new Label
            {
                Left = x,
                Top = 10,
                Width = 180,
                Height = 22,
                Text = $"SN: {brick.SerialNumber}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });

            tile.Controls.Add(new Label
            {
                Left = x,
                Top = 34,
                Width = 180,
                Height = 20,
                Text = $"Category: {brick.Category}"
            });

            tile.Controls.Add(new Label
            {
                Left = x,
                Top = 54,
                Width = 180,
                Height = 20,
                Text = $"Color: {brick.Color}"
            });

            tile.Controls.Add(new Label
            {
                Left = x,
                Top = 74,
                Width = 180,
                Height = 20,
                Text = $"Weight: {brick.Weight}g"
            });

            tile.Controls.Add(new Label
            {
                Left = x + 100,
                Top = 94,
                Width = 180,
                Height = 20,
                Text = $"Quantity: {brick.Quantity}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });

            Button btnAddQty = new Button
            {
                Text = "Add quantity",
                Width = 120,
                Height = 28,
                Left = x+66,
                Top = 120,
                Tag = brick.Id,
                Name = "btnAddQty"
            };

            if (brick.Category != null && brick.Category.Equals("CUSTOM", StringComparison.OrdinalIgnoreCase))
            {
                Button btnEdit = new Button
                {
                    Text = "Edit",
                    Width = 120,
                    Height = 28,
                    Left = x - 106,
                    Top = 120,
                    Tag = brick.Id,
                    Name = "editBrickBtn"
                };

                btnEdit.Click += BtnEdit_Click;
                tile.Controls.Add(btnEdit);
            }

            btnAddQty.Click += BtnAddQty_Click;
            tile.Controls.Add(btnAddQty);

            return tile;
        }

        private static void BtnAddQty_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is int brickId)
            {
                using FormAddBrickQuantity frm = new FormAddBrickQuantity(brickId);

                frm.QuantityUpdated += () =>
                {
                    if (Application.OpenForms["FormMagazyn"] is FormMagazyn mag)
                        mag.ReloadBricks();
                };

                frm.ShowDialog();
            }
        }

        private static void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is int brickId)
            {
                using FormEditBrick frm = new FormEditBrick(brickId);
                frm.BrickUpdated += () =>
                {
                    if (Application.OpenForms["FormMagazyn"] is FormMagazyn fm)
                        fm.ReloadBricks();
                };

                frm.ShowDialog();
            }
        }

    }
}
