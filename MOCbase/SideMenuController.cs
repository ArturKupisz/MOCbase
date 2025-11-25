using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace MOCbase
{
    public class SideMenuController
    {
        private readonly Panel panelMenu;
        private readonly Button btnMenu;
        private readonly System.Windows.Forms.Timer timerShow;
        private readonly System.Windows.Forms.Timer timerHide;
        private bool menuVisible = false;

        private readonly int menuWidth = 200;
        private readonly int speed = 20;

        public SideMenuController(Panel panelMenu, Button btnMenu)
        {
            this.panelMenu = panelMenu;
            this.btnMenu = btnMenu;

            panelMenu.Left = -menuWidth;
            panelMenu.Width = menuWidth;

            timerShow = new System.Windows.Forms.Timer { Interval = 10 };
            timerHide = new System.Windows.Forms.Timer { Interval = 10 };

            timerShow.Tick += TimerShow_Tick;
            timerHide.Tick += TimerHide_Tick;

            btnMenu.Click += BtnMenu_Click;
        }

        public void AttachAutoClose(Button btn)
        {
            btn.Click += (s, e) => CloseMenu();
        }

        private void BtnMenu_Click(object? sender, EventArgs e)
        {
            if (!menuVisible)
                timerShow.Start();
            else
                timerHide.Start();
        }

        private void TimerShow_Tick(object? sender, EventArgs e)
        {
            if (panelMenu.Left < 0)
                panelMenu.Left += speed;
            else
            {
                timerShow.Stop();
                menuVisible = true;
            }
        }

        private void TimerHide_Tick(object? sender, EventArgs e)
        {
            if (panelMenu.Left > -menuWidth)
                panelMenu.Left -= speed;
            else
            {
                timerHide.Stop();
                menuVisible = false;
            }
        }

        public void CloseMenu() { if (menuVisible) timerHide.Start(); }
        public void OpenMenu() { if (!menuVisible) timerShow.Start(); }
        public bool IsVisible => menuVisible;
    }
}
