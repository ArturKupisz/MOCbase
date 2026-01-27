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

            BuildUI();
            scrollTop = new ScrollTopController(flowStats, btnTop);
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
            BuildWarehouseShortageChart();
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

            series.Points.AddXY("Finished", finished);
            series.Points.AddXY("In Progress", inProgress);

            chart.Series.Add(series);
            chart.Legends.Add(new Legend());

            var card = CreateStatCard(
                "Project Status",
                "It shows how many projects are completed and how many are in progress.",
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
                "The most frequently used blocks",
                "Number of blocks assigned to all projects.",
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
                "The largest stock levels",
                "TOP blocks according to quantity available in stock.",
                chart
            ));
        }

        private void BuildWarehouseShortageChart()
        {
            Chart chart = new Chart();
            chart.ChartAreas.Add(new ChartArea());

            Series s = new Series
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true
            };

            chart.Series.Add(s);

            void Reload(int? projectId)
            {
                s.Points.Clear();

                var data = ProjectRepository.GetWarehouseShortages(projectId);

                foreach (var kv in data)
                    s.Points.AddXY(kv.Key, kv.Value);
            }

            Reload(null);

            var combo = CreateProjectComboBox(Reload);

            var card = CreateStatCard(
                "Out of stock",
                "Missing blocks from project requirements.",
                chart
            );

            card.Controls.Add(combo);
            card.Controls.SetChildIndex(combo, 2);

            flowStats.Controls.Add(card);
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

            s.Points.AddXY("Average", avg);
            chart.Series.Add(s);

            flowStats.Controls.Add(CreateStatCard(
                "Average number of blocks per project",
                "Average number of blocks required across all projects.",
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
                "The biggest projects",
                "Projects with the most required blocks.",
                chart
            ));
        }

        private void BuildCompletionChart()
        {
            Chart chart = new Chart();
            chart.ChartAreas.Add(new ChartArea());
            chart.Legends.Add(new Legend { Docking = Docking.Right });

            Series series = new Series
            {
                ChartType = SeriesChartType.Doughnut,
                IsValueShownAsLabel = true,
                LegendText = "#VALX"
            };

            chart.Series.Add(series);

            void Reload(int? projectId)
            {
                series.Points.Clear();

                double percent = ProjectRepository.GetAssignedCompletionPercent(projectId);

                series.Points.AddXY("Assigned (%)", percent);
                series.Points.AddXY("Missing (%)", 100 - percent);
            }

            Reload(null);

            var combo = CreateProjectComboBox(Reload);

            var card = CreateStatCard(
                "Degree of project implementation",
                "Percentage of assigned blocks relative to required blocks",
                chart
            );

            card.Controls.Add(combo);
            card.Controls.SetChildIndex(combo, 2);

            flowStats.Controls.Add(card);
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
                "The toughest projects",
                "Total weight of blocks used in the designs (g).",
                chart
            ));
        }

        private void BuildCategoryUsageChart()
        {
            Chart chart = new Chart();
            chart.ChartAreas.Add(new ChartArea());
            chart.Legends.Add(new Legend { Docking = Docking.Right });

            Series series = new Series
            {
                ChartType = SeriesChartType.Pie,
                IsValueShownAsLabel = true,
                LegendText = "#VALX"
            };

            chart.Series.Add(series);

            void Reload(int? projectId)
            {
                series.Points.Clear();

                var data = ProjectRepository.GetBrickCategoriesUsage(projectId);

                foreach (var kv in data)
                    series.Points.AddXY(kv.Key, kv.Value);
            }

            Reload(null);

            var combo = CreateProjectComboBox(Reload);

            var card = CreateStatCard(
                "Categories of blocks in projects",
                "Participation of the building block categories in the project.",
                chart
            );

            card.Controls.Add(combo);
            card.Controls.SetChildIndex(combo, 2);

            flowStats.Controls.Add(card);
        }

        private ComboBox CreateProjectComboBox(Action<int?> onChanged)
        {
            ComboBox cb = new ComboBox
            {
                Dock = DockStyle.Top,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Height = 30
            };

            cb.Items.Add(new ComboBoxItem("All projects", null));

            foreach (var p in ProjectRepository.GetAll())
                cb.Items.Add(new ComboBoxItem(p.Name, p.Id));

            cb.SelectedIndex = 0;

            cb.SelectedIndexChanged += (s, e) =>
            {
                if (cb.SelectedItem is ComboBoxItem item)
                    onChanged(item.Value);
            };

            return cb;
        }

        private class ComboBoxItem
        {
            public string Text { get; }
            public int? Value { get; }

            public ComboBoxItem(string text, int? value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString() => Text;
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            BuildUI();

            scrollTop = new ScrollTopController(flowStats, btnTop);
        }
    }
}
