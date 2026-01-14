using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOCbase
{
    public static class ThemeManager
    {
        public static bool IsDarkMode { get; private set; } = false;

        // Kolory paneli głównych
        private static readonly Color HeaderLight = Color.FromArgb(0, 120, 215);
        private static readonly Color HeaderDark = Color.FromArgb(28, 28, 28);

        private static readonly Color ScrollLight = Color.FromArgb(240, 240, 240);
        private static readonly Color ScrollDark = Color.FromArgb(45, 45, 45);

        private static readonly Color InstrukcjaLight = Color.FromArgb(220, 220, 220);
        private static readonly Color InstrukcjaDark = Color.FromArgb(64, 64, 64);

        private static readonly Color MenuLight = Color.FromArgb(200, 200, 200);
        private static readonly Color MenuDark = Color.FromArgb(55, 55, 55);

        private static readonly Color BtnMenuLight = Color.FromArgb(180, 180, 180);
        private static readonly Color BtnMenuDark = Color.FromArgb(70, 70, 70);

        // Kolory przycisków w panelMenu
        private static readonly Color MenuButtonLight = Color.FromArgb(210, 210, 210);
        private static readonly Color MenuButtonDark = Color.FromArgb(80, 80, 80);

        private static readonly Color MenuButtonHoverLight = Color.FromArgb(190, 190, 190);
        private static readonly Color MenuButtonHoverDark = Color.FromArgb(100, 100, 100);

        private static readonly Color ExitButtonLight = Color.FromArgb(230, 100, 100);
        private static readonly Color ExitButtonDark = Color.FromArgb(150, 40, 40);

        // Brick Tile Colors
        private static readonly Color TileLight = Color.FromArgb(250, 250, 250);
        private static readonly Color TileDark = Color.FromArgb(60, 60, 60);

        private static readonly Color TileBorderLight = Color.FromArgb(180, 180, 180);
        private static readonly Color TileBorderDark = Color.FromArgb(90, 90, 90);

        private static readonly Color PictureBackLight = Color.FromArgb(235, 235, 235);
        private static readonly Color PictureBackDark = Color.FromArgb(80, 80, 80);

        // Txt
        private static readonly Color ForeLight = Color.Black;
        private static readonly Color ForeDark = Color.WhiteSmoke;

        // btn add quantity
        private static readonly Color TileButtonLight = Color.FromArgb(230, 230, 230);
        private static readonly Color TileButtonDark = Color.FromArgb(90, 90, 90);

        private static readonly Color TileButtonHoverLight = Color.FromArgb(210, 210, 210);
        private static readonly Color TileButtonHoverDark = Color.FromArgb(120, 120, 120);

        public static void ApplyTheme(Form form)
        {
            if (form == null) return;

            form.BackColor = IsDarkMode
                ? Color.FromArgb(45, 45, 45)
                : Color.FromArgb(245, 245, 245);

            form.ForeColor = IsDarkMode ? ForeDark : ForeLight;

            foreach (Control ctrl in form.Controls)
                ApplyThemeToControl(ctrl);
        }

        private static void ApplyThemeToControl(Control ctrl)
        {
            string name = ctrl.Name.ToLower();

            if (name.Contains("header"))
            {
                ctrl.BackColor = IsDarkMode ? HeaderDark : HeaderLight;
                ctrl.ForeColor = IsDarkMode ? ForeDark : ForeLight;
            }
            else if (name.Contains("scroll"))
            {
                ctrl.BackColor = IsDarkMode ? ScrollDark : ScrollLight;
                ctrl.ForeColor = IsDarkMode ? ForeDark : ForeLight;
            }
            else if (name.Contains("instrukcja"))
            {
                ctrl.BackColor = IsDarkMode ? InstrukcjaDark : InstrukcjaLight;
                ctrl.ForeColor = IsDarkMode ? ForeDark : ForeLight;
            }
            else if (name.Contains("btnmenu"))
            {
                ctrl.BackColor = IsDarkMode ? BtnMenuDark : BtnMenuLight;
                ctrl.ForeColor = IsDarkMode ? ForeDark : ForeLight;
            }
            else if (name.Contains("panelmenu"))
            {
                ctrl.BackColor = IsDarkMode ? MenuDark : MenuLight;
                ctrl.ForeColor = IsDarkMode ? ForeDark : ForeLight;

                // do przycisków w panelMenu
                foreach (Control c in ctrl.Controls)
                {
                    if (c is Button btn)
                        StyleMenuButton(btn);
                }
            }
            else if (name.Contains("btnaddnewbrick"))
            {
                ctrl.BackColor = IsDarkMode ? TileButtonDark : TileButtonLight;
                ctrl.ForeColor = IsDarkMode ? TileButtonLight : TileButtonDark;

            }
            else if (ctrl.Name.Contains("tile") || ctrl.Tag?.ToString() == "brick-tile")
            {
                ctrl.BackColor = IsDarkMode ? TileDark : TileLight;
                ctrl.ForeColor = IsDarkMode ? ForeDark : ForeLight;

                // ustawienie border dla panelu
                if (ctrl is Panel p)
                    p.BorderStyle = BorderStyle.FixedSingle;

                // elementy w kafelku
                foreach (Control c in ctrl.Controls)
                {
                    if (c is PictureBox)
                    {
                        c.BackColor = IsDarkMode ? PictureBackDark : PictureBackLight;
                    }
                    else
                    {
                        c.ForeColor = IsDarkMode ? ForeDark : ForeLight;
                        c.BackColor = Color.Transparent;
                    }
                }
            }
            else if (ctrl is TextBox || ctrl is ComboBox)
            {
                ctrl.BackColor = IsDarkMode ? Color.FromArgb(50, 50, 50) : Color.White;
                ctrl.ForeColor = IsDarkMode ? ForeDark : ForeLight;

                if (ctrl is ComboBox cb)
                {
                    cb.FlatStyle = FlatStyle.Flat;
                }
            }
            else if (ctrl.Name.ToLower().Contains("addqty") || ctrl.Name.ToLower().Contains("editbrick"))
            {
                StyleTileButton(ctrl as Button);
            }
            else if (ctrl.Tag?.ToString() == "project-tile")
            {
                ctrl.BackColor = IsDarkMode ? TileDark : TileLight;
                ctrl.ForeColor = IsDarkMode ? ForeDark : ForeLight;

                foreach (Control c in ctrl.Controls)
                {
                    if (c is PictureBox)
                        c.BackColor = IsDarkMode ? PictureBackDark : PictureBackLight;
                    else
                        c.ForeColor = IsDarkMode ? ForeDark : ForeLight;
                }
            }
            else if (ctrl.Tag?.ToString() == "tile-button" && ctrl is Button btn)
            {
                StyleTileButton(btn);
            }



            foreach (Control child in ctrl.Controls)
                {
                    ApplyThemeToControl(child);
                }
        }

        private static void StyleTileButton(Button btn)
        {
            if (btn == null) return;

            btn.BackColor = IsDarkMode ? TileButtonDark : TileButtonLight;
            btn.ForeColor = IsDarkMode ? ForeDark : ForeLight;

            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = IsDarkMode ? Color.Gray : Color.Silver;

            // reset eventów żebyśmy nie duplikowali
            btn.MouseEnter -= TileBtn_MouseEnter;
            btn.MouseLeave -= TileBtn_MouseLeave;

            btn.MouseEnter += TileBtn_MouseEnter;
            btn.MouseLeave += TileBtn_MouseLeave;
        }

        private static void TileBtn_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = IsDarkMode ? TileButtonHoverDark : TileButtonHoverLight;
            }
        }

        private static void TileBtn_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = IsDarkMode ? TileButtonDark : TileButtonLight;
            }
        }

        private static void StyleMenuButton(Button btn)
        {
            string name = btn.Name.ToLower();

            if (name.Contains("exit"))
            {
                btn.BackColor = IsDarkMode ? ExitButtonDark : ExitButtonLight;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = IsDarkMode ? MenuButtonDark : MenuButtonLight;
                btn.ForeColor = IsDarkMode ? ForeDark : ForeLight;
            }

            // lepszy efekt hover
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter -= Btn_MouseEnter;
            btn.MouseLeave -= Btn_MouseLeave;
            btn.MouseEnter += Btn_MouseEnter;
            btn.MouseLeave += Btn_MouseLeave;
        }

        private static void Btn_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                string name = btn.Name.ToLower();

                if (name.Contains("exit"))
                    btn.BackColor = IsDarkMode ? ControlPaint.Light(ExitButtonDark) : ControlPaint.Light(ExitButtonLight);
                else
                    btn.BackColor = IsDarkMode ? MenuButtonHoverDark : MenuButtonHoverLight;
            }
        }

        private static void Btn_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                string name = btn.Name.ToLower();

                if (name.Contains("exit"))
                    btn.BackColor = IsDarkMode ? ExitButtonDark : ExitButtonLight;
                else
                    btn.BackColor = IsDarkMode ? MenuButtonDark : MenuButtonLight;
            }
        }

        public static void SetDarkMode(bool enabled)
        {
            IsDarkMode = enabled;

            SaveThemeSetting();

            foreach (Form f in Application.OpenForms)
                ApplyTheme(f);
        }

        private static void SaveThemeSetting()
        {
            try
            {
                using var conn = Database.GetConnection();
                conn.Open();

                // jeśli nie ma w tabeli Settings to wstawiamy
                using var countCmd = new SQLiteCommand("SELECT COUNT(*) FROM Settings;", conn);
                long cnt = (long)countCmd.ExecuteScalar();

                if (cnt == 0)
                {
                    using var ins = new SQLiteCommand("INSERT INTO Settings (DarkLight) VALUES (@value);", conn);
                    ins.Parameters.AddWithValue("@value", IsDarkMode ? 1 : 0);
                    ins.ExecuteNonQuery();
                }
                else
                {
                    using var upd = new SQLiteCommand("UPDATE Settings SET DarkLight = @value;", conn);
                    upd.Parameters.AddWithValue("@value", IsDarkMode ? 1 : 0);
                    upd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("SaveThemeSetting error: " + ex.Message);
            }
        }
    }
}
