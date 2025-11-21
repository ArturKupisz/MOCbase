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
        public static FlowLayoutPanel LoadBricksInto(Panel container)
        {
            if (container == null) throw new ArgumentNullException(nameof(container));

            container.Controls.Clear();

            var bricks = BrickRepository.GetAllBricks();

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
            {
                flow.Controls.Add(CreateBrickTile(brick));
            }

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
                Text = $"Kategoria: {brick.Category}"
            });

            tile.Controls.Add(new Label
            {
                Left = x,
                Top = 54,
                Width = 180,
                Height = 20,
                Text = $"Kolor: {brick.Color}"
            });

            tile.Controls.Add(new Label
            {
                Left = x,
                Top = 74,
                Width = 180,
                Height = 20,
                Text = $"Waga: {brick.Weight}g"
            });

            tile.Controls.Add(new Label
            {
                Left = x + 125,
                Top = 94,
                Width = 180,
                Height = 20,
                Text = $"Ilość: {brick.Quantity}",
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            });

            Button btnAddQty = new Button
            {
                Text = "Dodaj ilość",
                Width = 120,
                Height = 28,
                Left = x,
                Top = 120,
                Tag = brick.Id,
                Name = "btnAddQty"
            };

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
                    // znajdź aktualny FormMagazyn i odśwież
                    if (Application.OpenForms["FormMagazyn"] is FormMagazyn mag)
                    {
                        mag.ReloadBricks();
                    }
                };
                frm.ShowDialog();
            }
        }
    }
}
