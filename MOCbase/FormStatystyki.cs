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
            BuildTopInventoryChart();
            BuildMissingInventoryChart();
            BuildAverageBricksChart();
            BuildTopProjectsChart();
            BuildCompletionChart();
            BuildProjectWeightChart();
            BuildCategoryUsageChart();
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
        private void BuildTopInventoryChart()
        {
            var data = BrickRepository.GetTopInventoryBricks();

            Chart chart = new Chart();
            ChartArea area = new ChartArea();
            area.AxisX.Interval = 1;
            chart.ChartAreas.Add(area);

            Series s = new Series
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            foreach (var b in data)
                s.Points.AddXY(b.Serial, b.Qty);

            chart.Series.Add(s);

            flowStats.Controls.Add(CreateStatCard(
                "Największe stany magazynowe",
                "TOP klocki według ilości dostępnej w magazynie.",
                chart
            ));
        }

        private void BuildMissingInventoryChart()
        {
            var data = BrickRepository.GetMissingInventoryBricks();

            if (data.Count == 0)
                return;

            Chart chart = new Chart();
            ChartArea area = new ChartArea();
            area.AxisX.Interval = 1;
            chart.ChartAreas.Add(area);

            Series s = new Series
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = Color.IndianRed
            };

            foreach (var b in data)
                s.Points.AddXY(b.Serial, b.Missing);

            chart.Series.Add(s);

            flowStats.Controls.Add(CreateStatCard(
                "Braki magazynowe",
                "Klocki wymagane w projektach, których aktualnie brakuje w magazynie.",
                chart
            ));
        }

        private void BuildAverageBricksChart()
        {
            double avg = ProjectRepository.GetAverageBricksPerProject();

            Chart chart = new Chart();
            chart.ChartAreas.Add(new ChartArea());

            Series s = new Series
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            s.Points.AddXY("Średnia", avg);
            chart.Series.Add(s);

            flowStats.Controls.Add(CreateStatCard(
                "Średnia liczba klocków na projekt",
                "Uśredniona ilość wymaganych klocków we wszystkich projektach.",
                chart
            ));
        }

        private void BuildTopProjectsChart()
        {
            var data = ProjectRepository.GetTopProjectsByBricks();

            Chart chart = new Chart();
            ChartArea area = new ChartArea { AxisX = { Interval = 1 } };
            chart.ChartAreas.Add(area);

            Series s = new Series
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            foreach (var p in data)
                s.Points.AddXY(p.Name, p.Qty);

            chart.Series.Add(s);

            flowStats.Controls.Add(CreateStatCard(
                "Największe projekty",
                "Projekty z największą ilością wymaganych klocków.",
                chart
            ));
        }

        private void BuildCompletionChart()
        {
            double percent = ProjectRepository.GetAssignedCompletionPercent();

            Chart chart = new Chart();
            chart.ChartAreas.Add(new ChartArea());

            Legend legend = new Legend
            {
                Docking = Docking.Right,
                Font = new Font("Segoe UI", 9)
            };
            chart.Legends.Add(legend);

            Series s = new Series
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true,
                LegendText = "#VALX"
            };

            s.Points.AddXY("Przypisane (%)", percent);
            s.Points.AddXY("Brakujące (%)", 100 - percent);

            chart.Series.Add(s);

            flowStats.Controls.Add(CreateStatCard(
                "Stopień realizacji projektu",
                "Procent przypisanych klocków względem wszystkich wymaganych.",
                chart
            ));
        }

        private void BuildProjectWeightChart()
        {
            var data = ProjectRepository.GetTopProjectsByWeight();

            Chart chart = new Chart();
            ChartArea area = new ChartArea { AxisX = { Interval = 1 } };
            chart.ChartAreas.Add(area);

            Series s = new Series
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            foreach (var p in data)
                s.Points.AddXY(p.Name, p.Weight);

            chart.Series.Add(s);

            flowStats.Controls.Add(CreateStatCard(
                "Najcięższe projekty",
                "Całkowita waga klocków użytych w projektach (g).",
                chart
            ));
        }

        private void BuildCategoryUsageChart()
        {
            var data = ProjectRepository.GetBrickCategoriesUsage();

            Chart chart = new Chart();
            chart.ChartAreas.Add(new ChartArea());

            Legend legend = new Legend
            {
                Docking = Docking.Right,
                Font = new Font("Segoe UI", 9)
            };
            chart.Legends.Add(legend);

            Series s = new Series
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                LegendText = "#VALX"
            };

            foreach (var kv in data)
                s.Points.AddXY(kv.Key, kv.Value);

            chart.Series.Add(s);

            flowStats.Controls.Add(CreateStatCard(
                "Kategorie klocków w projektach",
                "Udział poszczególnych kategorii klocków we wszystkich projektach.",
                chart
            ));
        }

    }
}
