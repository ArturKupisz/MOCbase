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
    public partial class FormInputNumber : Form
    {
        public int Value { get; private set; }

        private NumericUpDown num;
        private Button btnOk;
        public FormInputNumber(string title, int maxValue)
        {
            InitializeComponent();
            Text = title;
            Width = 260;
            Height = 150;
            StartPosition = FormStartPosition.CenterParent;

            num = new NumericUpDown
            {
                Left = 20,
                Top = 20,
                Width = 200,
                Minimum = 1,
                Maximum = maxValue
            };

            btnOk = new Button
            {
                Text = "OK",
                Left = 20,
                Top = 60,
                Width = 200
            };

            btnOk.Click += (s, e) =>
            {
                Value = (int)num.Value;
                DialogResult = DialogResult.OK;
                Close();
            };

            Controls.Add(num);
            Controls.Add(btnOk);
        }
    }
}
