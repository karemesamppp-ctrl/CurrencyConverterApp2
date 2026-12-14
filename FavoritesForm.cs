using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public class FavoritesForm : Form
    {
        private CurrencyManager manager;
        private Action<string, string> onUsePair;
        private DataGridView dgvFav;
        private Button btnUse, btnDelete;

        public FavoritesForm(CurrencyManager currencyManager, Action<string, string> usePairCallback)
        {
            manager = currencyManager;
            onUsePair = usePairCallback;
            InitializeUI();
            RefreshGrid();
        }

        private void InitializeUI()
        {
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            Label lblHeader = new Label
            {
                Text = "التحويلات المفضلة",
                Font = new Font("Segoe UI", 15F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140),
                Location = new Point(20, 15),
                AutoSize = true
            };

            btnUse = new Button
            {
                Text = "استخدام الزوج",
                Location = new Point(20, 60),
                Width = 130,
                Height = 34,
                BackColor = Color.FromArgb(30, 100, 170),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnUse.Click += (s, e) => UseSelectedPair();

            btnDelete = new Button
            {
                Text = "حذف المحدد",
                Location = new Point(165, 60),
                Width = 120,
                Height = 34,
                BackColor = Color.IndianRed,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnDelete.Click += BtnDelete_Click;

            Label lblHint = new Label { Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج", Location = new Point(305, 68), AutoSize = true, ForeColor = Color.DimGray };

            dgvFav = new DataGridView
            {
                Location = new Point(20, 110),
                Size = new Size(680, 370),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvFav.Columns.Add(new DataGridViewTextBoxColumn { Name = "FromCurrency", HeaderText = "من عملة", DataPropertyName = "FromCurrency" });
            dgvFav.Columns.Add(new DataGridViewTextBoxColumn { Name = "ToCurrency", HeaderText = "إلى عملة", DataPropertyName = "ToCurrency" });
            dgvFav.CellDoubleClick += DgvFav_CellDoubleClick;

            this.Controls.AddRange(new Control[] { lblHeader, btnUse, btnDelete, lblHint, dgvFav });
        }

        private void RefreshGrid()
        {
            var rows = new List<object>();
            foreach (var pair in manager.Favorites)
            {
                rows.Add(new { FromCurrency = pair.Item1, ToCurrency = pair.Item2 });
            }
            dgvFav.DataSource = rows;
        }

        private void UseSelectedPair()
        {
            if (dgvFav.CurrentRow == null) return;
            string from = dgvFav.CurrentRow.Cells["FromCurrency"].Value.ToString();
            string to = dgvFav.CurrentRow.Cells["ToCurrency"].Value.ToString();
            onUsePair?.Invoke(from, to);
        }

        private void DgvFav_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // تجاهل النقر على رؤوس الأعمدة
            UseSelectedPair();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFav.CurrentRow == null) return;
            string from = dgvFav.CurrentRow.Cells["FromCurrency"].Value.ToString();
            string to = dgvFav.CurrentRow.Cells["ToCurrency"].Value.ToString();
            manager.RemoveFavorite(from, to);
            RefreshGrid();
        }
    }
}
