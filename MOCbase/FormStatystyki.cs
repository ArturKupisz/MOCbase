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
using System.Windows.Forms.DataVisualization.Charting;

namespace MOCbase
{
    public partial class FormStatystyki : Form
    {
        private readonly SideMenuController sideMenu;
        private ScrollTopController scrollTop;
        private FlowLayoutPanel flowStats;

        public FormStatystyki()
        {
            InitializeComponent();
            FormNavigator.SetCurrent(this);
            ThemeManager.ApplyTheme(this);

            sideMenu = new SideMenuController(panelMenu, btnMenu);
            sideMenu.AttachAutoClose(buttonProjekty);
            sideMenu.AttachAutoClose(buttonMagazyn);
            sideMenu.AttachAutoClose(buttonStatystyki);
            sideMenu.AttachAutoClose(btnStronaGlowna);
            sideMenu.AttachAutoClose(btnOptions);
            sideMenu.AttachAutoClose(btnExit);
            sideMenu.AttachAutoClose(btnTop);

            scrollTop = new ScrollTopController(panelScroll, btnTop);
            BuildUI();
        }
        public string FormName => "FormStatystyki";


        private void btnProjekty_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<FormProjekty>(this);
        }
        private void btnKolekcja_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<FormMagazyn>(this);
        }

        private void btnStatystyki_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<FormStatystyki>(this);
        }

        private void btnStronaGlowna_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<StronaGlowna>(this);
        }

        private void btnOptions_Click(object sender, EventArgs e)
        {
            FormNavigator.Open<FormOpcje>(this, asPopup: true);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to close the app?", "", MessageBoxButtons.YesNo);
            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
            else if (dialogResult == DialogResult.No)
            {
                return;
            }
        }

        private Panel CreateStatCard(string title, string description, Chart chart)
        {
            Panel card = new Panel
            {
                Width = panelInstrukcja.Width - 80,
                Height = 420,
                BackColor = Color.FromArgb(30, 30, 30),
                Margin = new Padding(10),
                Padding = new Padding(15)
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 30
            };

            Label lblDesc = new Label
            {
                Text = description,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gainsboro,
                Dock = DockStyle.Top,
                Height = 40
            };

            chart.Dock = DockStyle.Fill;

            card.Controls.Add(chart);
            card.Controls.Add(lblDesc);
            card.Controls.Add(lblTitle);

            return card;
        }

        private void BuildUI()
        {
            panelInstrukcja.Controls.Clear();

            flowStats = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(30)
            };

            panelInstrukcja.Controls.Add(flowStats);

            BuildProjectStatusChart();
            BuildBricksUsageChart();
        }

        private void BuildProjectStatusChart()
        {
            var projects = ProjectRepository.GetAll();

            int finished = projects.Count(p => p.Status == "Finished");
            int inProgress = projects.Count(p => p.Status != "Finished");

            Chart chart = new Chart();
            chart.ChartAreas.Add(new ChartArea());

            Series series = new Series
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            series.Points.AddXY("Skończone", finished);
            series.Points.AddXY("W trakcie", inProgress);

            chart.Series.Add(series);
            chart.Legends.Add(new Legend());

            var card = CreateStatCard(
                "Status projektów",
                "Pokazuje ile projektów jest zakończonych, a ile w trakcie realizacji.",
                chart
            );

            flowStats.Controls.Add(card);
        }

        private void BuildBricksUsageChart()
        {
            var data = ProjectRepository.GetMostUsedBricks(); // SerialNumber + Qty

            Chart chart = new Chart();
            ChartArea area = new ChartArea();
            area.AxisX.Interval = 1;
            chart.ChartAreas.Add(area);

            Series series = new Series
            {
                ChartType = SeriesChartType.Column,
                Color = Color.CornflowerBlue,
                IsValueShownAsLabel = true
            };

            foreach (var b in data)
                series.Points.AddXY(b.SerialNumber, b.TotalQty);

            chart.Series.Add(series);

            var card = CreateStatCard(
                "Najczęściej używane klocki",
                "Ilość klocków przypisanych do wszystkich projektów.",
                chart
            );

            flowStats.Controls.Add(card);
        }

    }
}
