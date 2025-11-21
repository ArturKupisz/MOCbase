using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MOCbase
{
    internal class ScrollTopController
    {
        private readonly ScrollableControl scrollArea;
        private readonly Button btnTop;
        private readonly System.Windows.Forms.Timer timerScroll;
        private readonly int scrollSpeed;

        public ScrollTopController(ScrollableControl scrollArea, Button btnTop, int scrollSpeed = 70)
        {
            this.scrollArea = scrollArea;
            this.btnTop = btnTop;
            this.scrollSpeed = scrollSpeed;

            timerScroll = new System.Windows.Forms.Timer { Interval = 10 };
            timerScroll.Tick += TimerScroll_Tick;

            btnTop.Click += BtnTop_Click;

            scrollArea.MouseWheel += UserInterrupt;
            scrollArea.Scroll += UserInterrupt;
            scrollArea.MouseDown += UserInterrupt;
        }

        private void BtnTop_Click(object? sender, EventArgs e)
        {
            timerScroll.Start();
        }

        private void UserInterrupt(object? sender, EventArgs e)
        {
            if (timerScroll.Enabled)
                timerScroll.Stop();
        }

        private void TimerScroll_Tick(object? sender, EventArgs e)
        {
            if (scrollArea.VerticalScroll.Value > 0)
            {
                int newValue = scrollArea.VerticalScroll.Value - scrollSpeed;
                if (newValue < 0) newValue = 0;

                scrollArea.VerticalScroll.Value = newValue;
            }
            else
            {
                timerScroll.Stop();
            }
        }

        public void ScrollToTopInstantly()
        {
            scrollArea.VerticalScroll.Value = 0;
        }

        public bool IsScrolling => timerScroll.Enabled;
    }
}
