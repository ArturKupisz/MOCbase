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
        public event Action? BrickAdded;
        public FormAddBrickToProject(int projectId)
        {
            InitializeComponent();

            this.projectId = projectId;

            Width = 600;
            Height = 500;
            Text = "Dodaj klocek do projektu";

            var list = new ListBox()
            {
                Left = 20,
                Top = 20,
                Width = 540,
                Height = 350,
                Name = "listBricks"
            };
            Controls.Add(list);

            var bricks = BrickRepository.GetAllBricks();
            foreach (var b in bricks)
                list.Items.Add($"{b.SerialNumber} | {b.Color} | Qty:{b.Quantity}");

            var txtQty = new TextBox()
            {
                Left = 20,
                Top = 390,
                Width = 100,
                Name = "txtQty"
            };
            Controls.Add(txtQty);

            var btnAdd = new Button()
            {
                Text = "Dodaj",
                Left = 150,
                Top = 388,
                Width = 100
            };
            btnAdd.Click += (s, e) =>
            {
                if (list.SelectedIndex < 0)
                {
                    MessageBox.Show("Wybierz klocek!");
                    return;
                }

                string selected = list.SelectedItem.ToString();
                string serial = selected.Split('|')[0].Trim();

                if (!int.TryParse(txtQty.Text, out int qty) || qty <= 0)
                {
                    MessageBox.Show("Podaj poprawną ilość!");
                    return;
                }

                ProjectRepository.AddBrickToProject(projectId, serial, qty);

                BrickAdded?.Invoke();
                Close();
            };

            Controls.Add(btnAdd);
        }
    }
}
