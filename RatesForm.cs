using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public class RatesForm : Form
    {
        private CurrencyManager manager;
        private ComboBox cmbDates;
        private Button btnImport;
        private DataGridView dgvRates;
        private Label lblCount;

        public RatesForm(CurrencyManager currencyManager)
        {
            manager = currencyManager;
            InitializeUI();
            LoadDates();
        }

        private void InitializeUI()
        {
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            Label lblHeader = new Label
            {
                Text = "أسعار العملات اليومية",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblDate = new Label { Text = "التاريخ:", Location = new Point(20, 62), AutoSize = true };
            cmbDates = new ComboBox
            {
                Location = new Point(80, 58),
                Width = 160,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDates.SelectedIndexChanged += CmbDates_SelectedIndexChanged;

            btnImport = new Button
            {
                Text = "استيراد JSON",
                Location = new Point(260, 56),
                Width = 130,
                Height = 32,
                BackColor = Color.FromArgb(30, 100, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnImport.Click += BtnImport_Click;

            lblCount = new Label { Text = "عدد العملات: 0", Location = new Point(410, 62), AutoSize = true, ForeColor = Color.DimGray };

            dgvRates = new DataGridView
            {
                Location = new Point(20, 105),
                Size = new Size(680, 380),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvRates.Columns.Add(new DataGridViewTextBoxColumn { Name = "Code", HeaderText = "الرمز", DataPropertyName = "Code" });
            dgvRates.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "العملة", DataPropertyName = "Name" });
            dgvRates.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Rate",
                HeaderText = "لكل دولار",
                DataPropertyName = "Rate",
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N4" }
            });

            this.Controls.AddRange(new Control[] { lblHeader, lblDate, cmbDates, btnImport, lblCount, dgvRates });
        }

        private void LoadDates()
        {
            cmbDates.Items.Clear();
            foreach (DateTime dt in manager.Archive.Keys)
            {
                cmbDates.Items.Add(dt.ToString("dd-MM-yyyy"));
            }

            if (cmbDates.Items.Count > 0)
            {
                cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
            }
            else
            {
                dgvRates.DataSource = null;
                lblCount.Text = "عدد العملات: 0 (لا توجد بيانات)";
            }
        }

        private void CmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedIndex < 0) return;

            DateTime selectedDate = manager.Archive.Keys[cmbDates.SelectedIndex];
            DailyRates dayRates = manager.Archive[selectedDate];

            var list = new List<object>();
            foreach (var kv in dayRates.rates)
            {
                list.Add(new
                {
                    Code = kv.Key,
                    Name = manager.GetCurrencyArabicName(kv.Key),
                    Rate = kv.Value
                });
            }

            dgvRates.DataSource = list;
            lblCount.Text = $"عدد العملات: {list.Count} | التاريخ: {selectedDate:dd-MM-yyyy}";
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Files (*.json)|*.json";
                ofd.Multiselect = true;
                ofd.Title = "اختر ملفات أسعار العملات";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    int success = 0, failed = 0;
                    foreach (string file in ofd.FileNames)
                    {
                        if (manager.LoadJsonFile(file)) success++;
                        else failed++;
                    }

                    LoadDates();
                    MessageBox.Show($"تم استيراد {success} ملف بنجاح.
فشل استيراد {failed} ملف.", "نتيجة الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }
}
