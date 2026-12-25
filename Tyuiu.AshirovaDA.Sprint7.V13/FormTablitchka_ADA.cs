using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Tyuiu.AshirovaDA.Sprint7.V13.Lib;

namespace Tyuiu.AshirovaDA.Sprint7.V13
{
    public partial class FormTablitchka_ADA : Form
    {
        private DataService ds = new DataService();
        private List<Country> countries = new List<Country>();
        private bool sortAscending = true;

        public FormTablitchka_ADA()
        {
            InitializeComponent();
            this.Text = "Спринт 7 | Вариант 13 | География | Аширова Д.А.";

            comboBoxFilter_ADA.Items.AddRange(new[] { "Все", "Развитые", "Развивающиеся" });
            comboBoxFilter_ADA.SelectedIndex = 0;

            // Привязка событий вручную (чтобы не зависеть от дизайнера)
            buttonOpenTab_ADA.Click += buttonOpenTab_ADA_Click;
            buttonSaveTab_ADA.Click += buttonSaveTab_ADA_Click;
            buttonSearchTab_ADA.Click += buttonSearchTab_ADA_Click;
            buttonFilterTab_ADA.Click += buttonFilterTab_ADA_Click;
            buttonSortPop_ADA.Click += buttonSortPop_ADA_Click;
            buttonStatsTab_ADA.Click += buttonStatsTab_ADA_Click;
            buttonChartTab_ADA.Click += buttonChartTab_ADA_Click;
            buttonInfoTab_ADA.Click += buttonInfoTab_ADA_Click;

            dataGridViewGeo_ADA.CellEndEdit += dataGridViewGeo_ADA_CellEndEdit;
            this.FormClosing += FormTablitchka_ADA_FormClosing;
        }

        private void buttonOpenTab_ADA_Click(object sender, EventArgs e)
        {
            var ofd = new OpenFileDialog { Filter = "CSV (*.csv)|*.csv" };
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                countries = ds.LoadFromCsv(ofd.FileName);
                RefreshGrid(countries);
            }
        }

        private void buttonSaveTab_ADA_Click(object sender, EventArgs e)
        {
            var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ds.SaveToCsv(sfd.FileName, countries);
                MessageBox.Show("Сохранено");
            }
        }

        private void buttonSearchTab_ADA_Click(object sender, EventArgs e)
        {
            var filtered = ds.SearchByName(countries, textBoxSearch_ADA.Text);
            RefreshGrid(filtered);
        }

        private void buttonFilterTab_ADA_Click(object sender, EventArgs e)
        {
            bool? dev = null;
            if (comboBoxFilter_ADA.SelectedIndex == 1) dev = true;
            else if (comboBoxFilter_ADA.SelectedIndex == 2) dev = false;
            var filtered = ds.FilterByDeveloped(countries, dev);
            RefreshGrid(filtered);
        }

        private void buttonSortPop_ADA_Click(object sender, EventArgs e)
        {
            var sorted = ds.SortByPopulation(countries, sortAscending);
            sortAscending = !sortAscending;
            RefreshGrid(sorted);
        }

        private void buttonStatsTab_ADA_Click(object sender, EventArgs e)
        {
            var avg = ds.GetAveragePopulation(countries);
            var maxArea = ds.GetMaxArea(countries);
            var minArea = ds.GetMinArea(countries);
            var sumPop = ds.GetSumPopulation(countries);
            var maxPop = ds.GetMaxPopulation(countries);
            var minPop = ds.GetMinPopulation(countries);
            var count = ds.GetTotalCount(countries);

            MessageBox.Show(
                $"Количество: {count}\n" +
                $"Сумма населения: {sumPop}\n" +
                $"Среднее население: {avg:F0}\n" +
                $"Макс население: {maxPop}\n" +
                $"Мин население: {minPop}\n" +
                $"Макс площадь: {maxArea}\n" +
                $"Мин площадь: {minArea}");
        }

        private void buttonChartTab_ADA_Click(object sender, EventArgs e)
        {
            chartGeo_ADA.Series.Clear();
            chartGeo_ADA.ChartAreas.Clear();
            chartGeo_ADA.Titles.Clear();

            // Заголовок диаграммы
            chartGeo_ADA.Titles.Add("Население стран (топ-10)");
            chartGeo_ADA.Titles[0].Font = new Font("Segoe UI", 12, FontStyle.Bold);

            ChartArea area = new ChartArea("MainArea");
            chartGeo_ADA.ChartAreas.Add(area);

            Series series = new Series("Население")
            {
                ChartType = SeriesChartType.Pie,
                ChartArea = "MainArea",
                IsValueShownAsLabel = false
            };

            var sorted = countries.OrderByDescending(c => c.Population).ToList();
            var top10 = sorted.Take(10).ToList();
            var others = sorted.Skip(10).ToList();

            foreach (var c in top10)
            {
                series.Points.AddXY(c.Name, c.Population);
            }

            if (others.Count > 0)
            {
                long othersSum = others.Sum(c => c.Population);
                series.Points.AddXY($"Остальные ({others.Count})", othersSum);
            }

            series.Label = "#PERCENT{P1}";
            series.LegendText = "#VALX";

            chartGeo_ADA.Series.Add(series);
            chartGeo_ADA.Update();
            chartGeo_ADA.Refresh();
        }

        private void buttonInfoTab_ADA_Click(object sender, EventArgs e)
        {
            FormInfo_ADA formInfo = new FormInfo_ADA();
            formInfo.ShowDialog();
        }

        private void RefreshGrid(List<Country> data)
        {
            dataGridViewGeo_ADA.Rows.Clear();
            foreach (var c in data)
            {
                dataGridViewGeo_ADA.Rows.Add(
                    c.Name, c.Capital, c.Area, c.IsDeveloped ? "Да" : "Нет",
                    c.Population, c.Nationality, c.Note);
            }
        }

        private void dataGridViewGeo_ADA_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= countries.Count) return;

            var row = dataGridViewGeo_ADA.Rows[e.RowIndex];
            var c = countries[e.RowIndex];

            c.Name = row.Cells[0].Value?.ToString() ?? "";
            c.Capital = row.Cells[1].Value?.ToString() ?? "";
            double.TryParse(row.Cells[2].Value?.ToString(), out double area);
            c.Area = area;
            c.IsDeveloped = row.Cells[3].Value?.ToString() == "Да";
            long.TryParse(row.Cells[4].Value?.ToString(), out long pop);
            c.Population = pop;
            c.Nationality = row.Cells[5].Value?.ToString() ?? "";
            c.Note = row.Cells[6].Value?.ToString() ?? "";
        }

        private void FormTablitchka_ADA_FormClosing(object sender, FormClosingEventArgs e)
        {
            var menu = Application.OpenForms["FormMenu_ADA"];
            if (menu != null) menu.Show();
        }

        private void buttonBack_ADA_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}