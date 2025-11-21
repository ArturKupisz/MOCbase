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
    public partial class FormOpcje : Form
    {
        public FormOpcje()
        {
            InitializeComponent();

            FormNavigator.SetCurrent(this);
            ThemeManager.ApplyTheme(this);

            chkDarkMode.Checked = ThemeManager.IsDarkMode;
            chkDarkMode.CheckedChanged += chkDarkMode_CheckedChanged;
        }

        private void chkDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            ThemeManager.SetDarkMode(chkDarkMode.Checked);
        }
    }
}
