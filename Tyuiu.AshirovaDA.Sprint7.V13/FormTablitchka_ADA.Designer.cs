namespace Tyuiu.AshirovaDA.Sprint7.V13
{
    partial class FormTablitchka_ADA
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTablitchka_ADA));
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            toolStripMain_ADA = new ToolStrip();
            buttonOpenTab_ADA = new ToolStripButton();
            buttonSaveTab_ADA = new ToolStripButton();
            buttonSearchTab_ADA = new ToolStripButton();
            buttonFilterTab_ADA = new ToolStripButton();
            buttonSortPop_ADA = new ToolStripButton();
            buttonStatsTab_ADA = new ToolStripButton();
            buttonChartTab_ADA = new ToolStripButton();
            buttonInfoTab_ADA = new ToolStripButton();
            toolTipMain_ADA = new ToolTip(components);
            labelSearch_ADA = new Label();
            labelFilter_ADA = new Label();
            textBoxSearch_ADA = new TextBox();
            comboBoxFilter_ADA = new ComboBox();
            dataGridViewGeo_ADA = new DataGridView();
            columnName_ADA = new DataGridViewTextBoxColumn();
            columnCapital_ADA = new DataGridViewTextBoxColumn();
            columnArea_ADA = new DataGridViewTextBoxColumn();
            columnDeveloped_ADA = new DataGridViewTextBoxColumn();
            columnPopulation_ADA = new DataGridViewTextBoxColumn();
            columnNationality_ADA = new DataGridViewTextBoxColumn();
            columnNote_ADA = new DataGridViewTextBoxColumn();
            chartGeo_ADA = new System.Windows.Forms.DataVisualization.Charting.Chart();
            buttonBack_ADA = new Button();
            toolStripMain_ADA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGeo_ADA).BeginInit();
            ((System.ComponentModel.ISupportInitialize)chartGeo_ADA).BeginInit();
            SuspendLayout();
            // 
            // toolStripMain_ADA
            // 
            toolStripMain_ADA.ImageScalingSize = new Size(24, 24);
            toolStripMain_ADA.Items.AddRange(new ToolStripItem[] { buttonOpenTab_ADA, buttonSaveTab_ADA, buttonSearchTab_ADA, buttonFilterTab_ADA, buttonSortPop_ADA, buttonStatsTab_ADA, buttonChartTab_ADA, buttonInfoTab_ADA });
            toolStripMain_ADA.Location = new Point(0, 0);
            toolStripMain_ADA.Name = "toolStripMain_ADA";
            toolStripMain_ADA.Size = new Size(1178, 33);
            toolStripMain_ADA.TabIndex = 0;
            toolStripMain_ADA.Text = "toolStrip1";
            // 
            // buttonOpenTab_ADA
            // 
            buttonOpenTab_ADA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonOpenTab_ADA.Image = (Image)resources.GetObject("buttonOpenTab_ADA.Image");
            buttonOpenTab_ADA.ImageTransparentColor = Color.Magenta;
            buttonOpenTab_ADA.Name = "buttonOpenTab_ADA";
            buttonOpenTab_ADA.Size = new Size(34, 28);
            buttonOpenTab_ADA.Text = "Открыть";
            buttonOpenTab_ADA.ToolTipText = "Открыть CSV";
            // 
            // buttonSaveTab_ADA
            // 
            buttonSaveTab_ADA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonSaveTab_ADA.Image = (Image)resources.GetObject("buttonSaveTab_ADA.Image");
            buttonSaveTab_ADA.ImageTransparentColor = Color.Magenta;
            buttonSaveTab_ADA.Name = "buttonSaveTab_ADA";
            buttonSaveTab_ADA.Size = new Size(34, 28);
            buttonSaveTab_ADA.Text = "Сохранить";
            buttonSaveTab_ADA.ToolTipText = "Сохранить CSV";
            // 
            // buttonSearchTab_ADA
            // 
            buttonSearchTab_ADA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonSearchTab_ADA.Image = (Image)resources.GetObject("buttonSearchTab_ADA.Image");
            buttonSearchTab_ADA.ImageTransparentColor = Color.Magenta;
            buttonSearchTab_ADA.Name = "buttonSearchTab_ADA";
            buttonSearchTab_ADA.Size = new Size(34, 28);
            buttonSearchTab_ADA.Text = "Поиск";
            buttonSearchTab_ADA.ToolTipText = "Поиск по названию";
            // 
            // buttonFilterTab_ADA
            // 
            buttonFilterTab_ADA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonFilterTab_ADA.Image = (Image)resources.GetObject("buttonFilterTab_ADA.Image");
            buttonFilterTab_ADA.ImageTransparentColor = Color.Magenta;
            buttonFilterTab_ADA.Name = "buttonFilterTab_ADA";
            buttonFilterTab_ADA.Size = new Size(34, 28);
            buttonFilterTab_ADA.Text = "Фильтр";
            buttonFilterTab_ADA.ToolTipText = "Фильтр по развитости";
            // 
            // buttonSortPop_ADA
            // 
            buttonSortPop_ADA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonSortPop_ADA.Image = (Image)resources.GetObject("buttonSortPop_ADA.Image");
            buttonSortPop_ADA.ImageTransparentColor = Color.Magenta;
            buttonSortPop_ADA.Name = "buttonSortPop_ADA";
            buttonSortPop_ADA.Size = new Size(34, 28);
            buttonSortPop_ADA.Text = "Сортировка";
            buttonSortPop_ADA.ToolTipText = "Сортировка по населению";
            // 
            // buttonStatsTab_ADA
            // 
            buttonStatsTab_ADA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonStatsTab_ADA.Image = (Image)resources.GetObject("buttonStatsTab_ADA.Image");
            buttonStatsTab_ADA.ImageTransparentColor = Color.Magenta;
            buttonStatsTab_ADA.Name = "buttonStatsTab_ADA";
            buttonStatsTab_ADA.Size = new Size(34, 28);
            buttonStatsTab_ADA.Text = "Статистика";
            buttonStatsTab_ADA.ToolTipText = "Показать статистику";
            // 
            // buttonChartTab_ADA
            // 
            buttonChartTab_ADA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonChartTab_ADA.Image = (Image)resources.GetObject("buttonChartTab_ADA.Image");
            buttonChartTab_ADA.ImageTransparentColor = Color.Magenta;
            buttonChartTab_ADA.Name = "buttonChartTab_ADA";
            buttonChartTab_ADA.Size = new Size(34, 28);
            buttonChartTab_ADA.Text = "График";
            buttonChartTab_ADA.ToolTipText = "Построить диаграмму";
            // 
            // buttonInfoTab_ADA
            // 
            buttonInfoTab_ADA.DisplayStyle = ToolStripItemDisplayStyle.Image;
            buttonInfoTab_ADA.Image = (Image)resources.GetObject("buttonInfoTab_ADA.Image");
            buttonInfoTab_ADA.ImageTransparentColor = Color.Magenta;
            buttonInfoTab_ADA.Name = "buttonInfoTab_ADA";
            buttonInfoTab_ADA.Size = new Size(34, 28);
            buttonInfoTab_ADA.Text = "?";
            buttonInfoTab_ADA.ToolTipText = "О программе";
            // 
            // labelSearch_ADA
            // 
            labelSearch_ADA.AutoSize = true;
            labelSearch_ADA.Location = new Point(20, 45);
            labelSearch_ADA.Name = "labelSearch_ADA";
            labelSearch_ADA.Size = new Size(67, 25);
            labelSearch_ADA.TabIndex = 1;
            labelSearch_ADA.Text = "Поиск:";
            // 
            // labelFilter_ADA
            // 
            labelFilter_ADA.AutoSize = true;
            labelFilter_ADA.Location = new Point(280, 45);
            labelFilter_ADA.Name = "labelFilter_ADA";
            labelFilter_ADA.Size = new Size(75, 25);
            labelFilter_ADA.TabIndex = 2;
            labelFilter_ADA.Text = "Фильтр:";
            // 
            // textBoxSearch_ADA
            // 
            textBoxSearch_ADA.Location = new Point(93, 42);
            textBoxSearch_ADA.Name = "textBoxSearch_ADA";
            textBoxSearch_ADA.PlaceholderText = "Название страны";
            textBoxSearch_ADA.Size = new Size(150, 31);
            textBoxSearch_ADA.TabIndex = 3;
            // 
            // comboBoxFilter_ADA
            // 
            comboBoxFilter_ADA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilter_ADA.FormattingEnabled = true;
            comboBoxFilter_ADA.Location = new Point(361, 40);
            comboBoxFilter_ADA.Name = "comboBoxFilter_ADA";
            comboBoxFilter_ADA.Size = new Size(150, 33);
            comboBoxFilter_ADA.TabIndex = 4;
            // 
            // dataGridViewGeo_ADA
            // 
            dataGridViewGeo_ADA.AllowUserToAddRows = false;
            dataGridViewGeo_ADA.AllowUserToDeleteRows = false;
            dataGridViewGeo_ADA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewGeo_ADA.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewGeo_ADA.Columns.AddRange(new DataGridViewColumn[] { columnName_ADA, columnCapital_ADA, columnArea_ADA, columnDeveloped_ADA, columnPopulation_ADA, columnNationality_ADA, columnNote_ADA });
            dataGridViewGeo_ADA.Location = new Point(20, 90);
            dataGridViewGeo_ADA.MultiSelect = false;
            dataGridViewGeo_ADA.Name = "dataGridViewGeo_ADA";
            dataGridViewGeo_ADA.RowHeadersVisible = false;
            dataGridViewGeo_ADA.RowHeadersWidth = 62;
            dataGridViewGeo_ADA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewGeo_ADA.Size = new Size(600, 500);
            dataGridViewGeo_ADA.TabIndex = 5;
            // 
            // columnName_ADA
            // 
            columnName_ADA.HeaderText = "Название страны";
            columnName_ADA.MinimumWidth = 8;
            columnName_ADA.Name = "columnName_ADA";
            columnName_ADA.Width = 140;
            // 
            // columnCapital_ADA
            // 
            columnCapital_ADA.HeaderText = "Столица";
            columnCapital_ADA.MinimumWidth = 8;
            columnCapital_ADA.Name = "columnCapital_ADA";
            columnCapital_ADA.Width = 120;
            // 
            // columnArea_ADA
            // 
            columnArea_ADA.HeaderText = "Площадь";
            columnArea_ADA.MinimumWidth = 8;
            columnArea_ADA.Name = "columnArea_ADA";
            columnArea_ADA.Width = 120;
            // 
            // columnDeveloped_ADA
            // 
            columnDeveloped_ADA.HeaderText = "Развитая";
            columnDeveloped_ADA.MinimumWidth = 8;
            columnDeveloped_ADA.Name = "columnDeveloped_ADA";
            columnDeveloped_ADA.Width = 120;
            // 
            // columnPopulation_ADA
            // 
            columnPopulation_ADA.HeaderText = "Население";
            columnPopulation_ADA.MinimumWidth = 8;
            columnPopulation_ADA.Name = "columnPopulation_ADA";
            columnPopulation_ADA.Width = 120;
            // 
            // columnNationality_ADA
            // 
            columnNationality_ADA.HeaderText = "Национальность";
            columnNationality_ADA.MinimumWidth = 8;
            columnNationality_ADA.Name = "columnNationality_ADA";
            columnNationality_ADA.Width = 120;
            // 
            // columnNote_ADA
            // 
            columnNote_ADA.HeaderText = "Примечание";
            columnNote_ADA.MinimumWidth = 8;
            columnNote_ADA.Name = "columnNote_ADA";
            columnNote_ADA.Width = 120;
            // 
            // chartGeo_ADA
            // 
            chartGeo_ADA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            chartArea4.Name = "ChartArea1";
            chartGeo_ADA.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            chartGeo_ADA.Legends.Add(legend4);
            chartGeo_ADA.Location = new Point(640, 90);
            chartGeo_ADA.Name = "chartGeo_ADA";
            chartGeo_ADA.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Pastel;
            series4.ChartArea = "ChartArea1";
            series4.Legend = "Legend1";
            series4.Name = "Series1";
            chartGeo_ADA.Series.Add(series4);
            chartGeo_ADA.Size = new Size(520, 500);
            chartGeo_ADA.TabIndex = 6;
            chartGeo_ADA.Text = "chart1";
            // 
            // buttonBack_ADA
            // 
            buttonBack_ADA.Location = new Point(1048, 36);
            buttonBack_ADA.Name = "buttonBack_ADA";
            buttonBack_ADA.Size = new Size(112, 34);
            buttonBack_ADA.TabIndex = 7;
            buttonBack_ADA.Text = "Назад";
            buttonBack_ADA.UseVisualStyleBackColor = true;
            buttonBack_ADA.Click += buttonBack_ADA_Click;
            // 
            // FormTablitchka_ADA
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1178, 644);
            Controls.Add(buttonBack_ADA);
            Controls.Add(chartGeo_ADA);
            Controls.Add(dataGridViewGeo_ADA);
            Controls.Add(comboBoxFilter_ADA);
            Controls.Add(textBoxSearch_ADA);
            Controls.Add(labelFilter_ADA);
            Controls.Add(labelSearch_ADA);
            Controls.Add(toolStripMain_ADA);
            Name = "FormTablitchka_ADA";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 7 | Вариант 13 | География | Аширова Д.А.";
            toolStripMain_ADA.ResumeLayout(false);
            toolStripMain_ADA.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewGeo_ADA).EndInit();
            ((System.ComponentModel.ISupportInitialize)chartGeo_ADA).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStripMain_ADA;
        private ToolStripButton buttonOpenTab_ADA;
        private ToolStripButton buttonSaveTab_ADA;
        private ToolStripButton buttonSearchTab_ADA;
        private ToolStripButton buttonFilterTab_ADA;
        private ToolStripButton buttonSortPop_ADA;
        private ToolStripButton buttonStatsTab_ADA;
        private ToolStripButton buttonChartTab_ADA;
        private ToolStripButton buttonInfoTab_ADA;
        private ToolTip toolTipMain_ADA;
        private Label labelSearch_ADA;
        private Label labelFilter_ADA;
        private TextBox textBoxSearch_ADA;
        private ComboBox comboBoxFilter_ADA;
        private DataGridView dataGridViewGeo_ADA;
        private DataGridViewTextBoxColumn columnName_ADA;
        private DataGridViewTextBoxColumn columnCapital_ADA;
        private DataGridViewTextBoxColumn columnArea_ADA;
        private DataGridViewTextBoxColumn columnDeveloped_ADA;
        private DataGridViewTextBoxColumn columnPopulation_ADA;
        private DataGridViewTextBoxColumn columnNationality_ADA;
        private DataGridViewTextBoxColumn columnNote_ADA;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGeo_ADA;
        private Button buttonBack_ADA;
    }
}