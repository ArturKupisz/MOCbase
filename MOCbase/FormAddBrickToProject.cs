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
    public partial class FormAddBrickToProject : Form
    {
        private int projectId;
        private List<Brick> allBricks = new();

        public event Action? BrickAdded;

        private ListBox list;
        private TextBox txtQty;
        private TextBox txtSearch;
        public FormAddBrickToProject(int projectId)
        {
            InitializeComponent();

            this.projectId = projectId;

            Width = 600;
            Height = 520;
            Text = "Add brick to the project";

            txtSearch = new TextBox
            {
                Left = 20,
                Top = 15,
                Width = 300,
                PlaceholderText = "Search by Sereal number..."
            };
            txtSearch.TextChanged += TxtSearch_TextChanged;
            Controls.Add(txtSearch);

            list = new ListBox
            {
                Left = 20,
                Top = 45,
                Width = 540,
                Height = 320,
                Name = "listBricks"
            };
            Controls.Add(list);

            txtQty = new TextBox
            {
                Left = 20,
                Top = 380,
                Width = 100,
                Name = "txtQty",
                PlaceholderText = "Quantity"
            };
            Controls.Add(txtQty);

            var btnAdd = new Button
            {
                Text = "Add",
                Left = 150,
                Top = 378,
                Width = 100
            };
            btnAdd.Click += BtnAdd_Click;
            Controls.Add(btnAdd);

            LoadBricks();
        }
        private void LoadBricks()
        {
            var usedBrickIds = ProjectRepository.GetBrickIdsForProject2(projectId);

            allBricks = BrickRepository
                .GetAllBricks()
                .Where(b => !usedBrickIds.Contains(b.Id))
                .ToList();

            RefreshList(allBricks);
        }


        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim().ToLower();

            var filtered = allBricks
                .Where(b => b.SerialNumber.ToLower().Contains(filter))
                .ToList();

            RefreshList(filtered);
        }

        private void RefreshList(List<Brick> bricks)
        {
            list.Items.Clear();

            foreach (var b in bricks)
            {
                list.Items.Add(new BrickListItem(b));
            }
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (list.SelectedItem is not BrickListItem item)
            {
                MessageBox.Show("Choose a brick!");
                return;
            }

            if (!int.TryParse(txtQty.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Enter a proper quantity!");
                return;
            }

            ProjectRepository.AddBrickToProject(
                projectId,
                item.Brick.SerialNumber,
                qty
            );

            BrickAdded?.Invoke();
            Close();
        }

        private class BrickListItem
        {
            public Brick Brick { get; }

            public BrickListItem(Brick brick)
            {
                Brick = brick;
            }

            public override string ToString()
            {
                return $"{Brick.SerialNumber} | {Brick.Color} | Magazyn: {Brick.Quantity}";
            }
        }
    }
}
