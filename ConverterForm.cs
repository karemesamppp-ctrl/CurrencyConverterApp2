using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public class ConverterForm : Form
    {
        private CurrencyManager manager;
        private Label lblLatestDate, lblUnitRate;
        private ComboBox cmbFrom, cmbTo;
        private TextBox txtAmount, txtResult;
        private Button btnSwap, btnConvert, btnAddFav;

        public ConverterForm(CurrencyManager currencyManager, string preFrom = null, string preTo = null)
        {
            manager = currencyManager;
            InitializeUI();
            LoadCurrencies(preFrom, preTo);
        }

        private void InitializeUI()
        {
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10.5F);

            Label lblHeader = new Label
            {
                Text = "تحويل العملات",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140),
                Location = new Point(20, 15),
                AutoSize = true
            };

            lblLatestDate = new Label { Text = "أحدث تاريخ للأسعار: -", Location = new Point(20, 55), AutoSize = true, ForeColor = Color.DimGray };

            Label lblFrom = new Label { Text = "من عملة:", Location = new Point(20, 100), AutoSize = true };
            cmbFrom = new ComboBox { Location = new Point(150, 97), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            btnSwap = new Button { Text = "تبديل العملات ⇄", Location = new Point(350, 96), Width = 130, Height = 30 };
            btnSwap.Click += BtnSwap_Click;

            Label lblTo = new Label { Text = "إلى عملة:", Location = new Point(20, 145), AutoSize = true };
            cmbTo = new ComboBox { Location = new Point(150, 142), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblAmount = new Label { Text = "المبلغ:", Location = new Point(20, 190), AutoSize = true };
            txtAmount = new TextBox { Location = new Point(150, 187), Width = 180, Text = "100" };

            Label lblResult = new Label { Text = "المبلغ بعد التحويل:", Location = new Point(20, 235), AutoSize = true };
            txtResult = new TextBox { Location = new Point(150, 232), Width = 180, ReadOnly = true, BackColor = Color.WhiteSmoke };

            lblUnitRate = new Label { Text = "", Location = new Point(150, 275), AutoSize = true, ForeColor = Color.FromArgb(30, 100, 170), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            btnConvert = new Button
            {
                Text = "تحويل",
                Location = new Point(150, 315),
                Width = 110,
                Height = 36,
                BackColor = Color.FromArgb(30, 100, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnConvert.Click += (s, e) => DoConvert(true);

            btnAddFav = new Button
            {
                Text = "إضافة للمفضلة",
                Location = new Point(275, 315),
                Width = 135,
                Height = 36,
                BackColor = Color.FromArgb(40, 140, 90),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnAddFav.Click += BtnAddFav_Click;

            cmbFrom.SelectedIndexChanged += (s, e) => DoConvert(false);
            cmbTo.SelectedIndexChanged += (s, e) => DoConvert(false);
            txtAmount.TextChanged += (s, e) => DoConvert(false);

            this.Controls.AddRange(new Control[] { lblHeader, lblLatestDate, lblFrom, cmbFrom, btnSwap, lblTo, cmbTo, lblAmount, txtAmount, lblResult, txtResult, lblUnitRate, btnConvert, btnAddFav });
        }

        private void LoadCurrencies(string preFrom, string preTo)
        {
            DailyRates latest = manager.GetLatestRates();
            if (latest == null)
            {
                lblLatestDate.Text = "لا توجد ملفات أسعار محملة.";
                return;
            }

            lblLatestDate.Text = $"أحدث تاريخ للأسعار: {latest.ParsedDate:dd-MM-yyyy}";
            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            foreach (string code in latest.rates.Keys)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            cmbFrom.SelectedItem = (!string.IsNullOrEmpty(preFrom) && cmbFrom.Items.Contains(preFrom)) ? preFrom : "USD";
            cmbTo.SelectedItem = (!string.IsNullOrEmpty(preTo) && cmbTo.Items.Contains(preTo)) ? preTo : (cmbTo.Items.Contains("ILS") ? "ILS" : cmbTo.Items[0]);

            DoConvert(false);
        }

        private void DoConvert(bool showError)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text, out amount) || amount < 0)
            {
                txtResult.Clear();
                if (showError)
                    MessageBox.Show("الرجاء إدخال مبلغ رقمي غير سالب.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            decimal result = manager.Convert(amount, from, to);
            decimal unit = manager.GetUnitRate(from, to);

            txtResult.Text = result.ToString("N4");
            lblUnitRate.Text = $"1 {from} = {unit:N6} {to}";
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
            DoConvert(false);
        }

        private void BtnAddFav_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            if (manager.AddFavorite(from, to))
                MessageBox.Show($"تمت إضافة الزوج ({from} → {to}) إلى المفضلة.", "تمت الإضافة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show("هذا الزوج موجود في المفضلة مسبقاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
