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
    public partial class FormAddProject : Form
    {
        public event Action? ProjectCreated;

        private TextBox txtName;
        private TextBox txtDesc;
        private Button btnSave;
        private Button btnCancel;
        public FormAddProject()
        {
            InitializeComponent();

            BuildUI();
            ThemeManager.ApplyTheme(this);
        }
        private void BuildUI()
        {
            Width = 500;
            Height = 320;
            Text = "New Project";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            Label lblName = new Label
            {
                Text = "Project Name",
                Left = 20,
                Top = 20,
                Width = 200
            };

            txtName = new TextBox
            {
                Left = 20,
                Top = 45,
                Width = 440
            };

            Label lblDesc = new Label
            {
                Text = "Project Description",
                Left = 20,
                Top = 80,
                Width = 200
            };

            txtDesc = new TextBox
            {
                Left = 20,
                Top = 105,
                Width = 440,
                Height = 80,
                Multiline = true
            };

            btnSave = new Button
            {
                Text = "Create Project",
                Left = 260,
                Top = 210,
                Width = 200
            };
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel",
                Left = 20,
                Top = 210,
                Width = 200
            };
            btnCancel.Click += (s, e) => Close();

            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(lblDesc);
            Controls.Add(txtDesc);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string desc = txtDesc.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Enter a project name");
                return;
            }

            ProjectRepository.CreateProject(name, desc);

            ProjectCreated?.Invoke();
            Close();
        }
    }
}
