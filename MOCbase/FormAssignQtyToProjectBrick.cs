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
    public partial class FormAssignQtyToProjectBrick : Form
    {
        private ProjectBrick brick;
        private int projectId;

        public event Action? QtyAssigned;
        public FormAssignQtyToProjectBrick(ProjectBrick brick, int projectId)
        {
            InitializeComponent();
            this.brick = brick;
            this.projectId = projectId;

            Text = "Add quantity";
            Width = 300;
            Height = 150;

            var label = new Label()
            { Left = 20, Top = 20, Width = 45, Text = "Quantity:" };
            Controls.Add(label);

            var txtQty = new TextBox()
            { Left = 80, Top = 18, Width = 100, Name = "txtQty" };
            Controls.Add(txtQty);

            var btnOk = new Button()
            { Text = "OK", Left = 80, Top = 60, Width = 100 };
            btnOk.Click += (s, e) =>
            {
                if (!int.TryParse(txtQty.Text, out int qty) || qty <= 0)
                {
                    MessageBox.Show("Please enter the correct quantity!");
                    return;
                }

                ProjectRepository.IncreaseBrickQty(projectId, brick.SerialNumber, qty);
                QtyAssigned?.Invoke();
                Close();
            };

            Controls.Add(btnOk);
        }
    }
}
