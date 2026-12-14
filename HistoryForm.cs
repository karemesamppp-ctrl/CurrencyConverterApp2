using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public class HistoryForm : Form
    {
        private CurrencyManager manager;
        private DateTimePicker dtpFrom, dtpTo;
        private ComboBox cmbCurrency;
        private Button btnShow;
        private Label lblStats;
        private Chart chartHistory;

        public HistoryForm(CurrencyManager currencyManager)
        {
            manager = currencyManager;
            InitializeUI();
            LoadInitialValues();
        }

        private void InitializeUI()
        {
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            Label lblHeader = new Label
            {
                Text = "التحليل التاريخي مقابل الدولار",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblFrom = new Label { Text = "من تاريخ:", Location = new Point(20, 62), AutoSize = true };
            dtpFrom = new DateTimePicker { Location = new Point(85, 58), Width = 125, Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy" };

            Label lblTo = new Label { Text = "إلى تاريخ:", Location = new Point(225, 62), AutoSize = true };
            dtpTo = new DateTimePicker { Location = new Point(290, 58), Width = 125, Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy" };

            Label lblCurr = new Label { Text = "العملة:", Location = new Point(430, 62), AutoSize = true };
            cmbCurrency = new ComboBox { Location = new Point(485, 58), Width = 95, DropDownStyle = ComboBoxStyle.DropDownList };

            btnShow = new Button
            {
                Text = "عرض الرسم",
                Location = new Point(595, 56),
                Width = 105,
                Height = 30,
                BackColor = Color.FromArgb(30, 100, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnShow.Click += BtnShow_Click;

            chartHistory = new Chart
            {
                Location = new Point(20, 105),
                Size = new Size(680, 330),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "السعر لكل دولار";
            area.AxisY.IsStartedFromZero = false;
            chartHistory.ChartAreas.Add(area);

            lblStats = new Label
            {
                Text = "الإحصاءات: اختر الفترة واضغط عرض الرسم",
                Location = new Point(20, 450),
                AutoSize = true,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140)
            };

            this.Controls.AddRange(new Control[] { lblHeader, lblFrom, dtpFrom, lblTo, dtpTo, lblCurr, cmbCurrency, btnShow, chartHistory, lblStats });
        }

        private void LoadInitialValues()
        {
            if (manager.Archive.Count == 0) return;

            dtpFrom.Value = manager.Archive.Keys[0];
            dtpTo.Value = manager.Archive.Keys[manager.Archive.Count - 1];

            var latest = manager.GetLatestRates();
            cmbCurrency.Items.Clear();
            foreach (string code in latest.rates.Keys)
            {
                if (code != "USD")
                    cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Contains("ILS"))
                cmbCurrency.SelectedItem = "ILS";
            else if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;

            BtnShow_Click(null, null);
        }

        private void BtnShow_Click(object sender, EventArgs e)
        {
            if (cmbCurrency.SelectedItem == null) return;

            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            if (from > to)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل أو مساوياً لتاريخ النهاية.", "خطأ في الفترة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string code = cmbCurrency.SelectedItem.ToString();
            List<KeyValuePair<DateTime, decimal>> points = new List<KeyValuePair<DateTime, decimal>>();

            foreach (var entry in manager.Archive)
            {
                if (entry.Key >= from && entry.Key <= to && entry.Value.rates.ContainsKey(code))
                {
                    points.Add(new KeyValuePair<DateTime, decimal>(entry.Key, entry.Value.rates[code]));
                }
            }

            chartHistory.Series.Clear();
            if (points.Count == 0)
            {
                lblStats.Text = "لا توجد بيانات متاحة خلال الفترة المحددة.";
                MessageBox.Show("لا توجد بيانات متاحة خلال هذه الفترة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Series series = new Series(code)
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                Color = Color.FromArgb(30, 100, 170)
            };

            foreach (var p in points)
            {
                series.Points.AddXY(p.Key.ToString("dd-MM"), p.Value);
            }
            chartHistory.Series.Add(series);

            decimal minVal = points.Min(p => p.Value);
            decimal maxVal = points.Max(p => p.Value);
            decimal avgVal = points.Average(p => p.Value);

            lblStats.Text = $"عدد الأيام: {points.Count}   |   أدنى سعر: {minVal:N4}   |   أعلى سعر: {maxVal:N4}   |   المتوسط: {avgVal:N4}";
        }
    }
}
