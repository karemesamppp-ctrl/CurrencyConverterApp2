using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public class MainForm : Form
    {
        private CurrencyManager manager;
        private Panel pnlSidebar, pnlContent;
        private Button btnToggle, btnHome, btnRates, btnConvert, btnFav, btnHistory, btnLogout;
        private bool sidebarExpanded = true;
        private Form activeForm = null;

        public bool IsLoggedOut { get; private set; }

        public MainForm()
        {
            manager = new CurrencyManager();
            manager.LoadDefaultFolder();
            InitializeUI();
            OpenChildForm(new HomeForm());
        }

        private void InitializeUI()
        {
            this.Text = "Currency Converter Application - نظام تحويل العملات";
            this.Size = new Size(960, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Font = new Font("Segoe UI", 10F);

            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left, // مع RightToLeftLayout = true يظهر على اليمين
                Width = 200,
                BackColor = Color.FromArgb(25, 65, 115)
            };

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };

            btnToggle = CreateMenuButton("☰  القائمة", 10);
            btnHome = CreateMenuButton("الرئيسية", 65);
            btnRates = CreateMenuButton("أسعار العملات", 115);
            btnConvert = CreateMenuButton("تحويل العملات", 165);
            btnFav = CreateMenuButton("المفضلة", 215);
            btnHistory = CreateMenuButton("التحليل التاريخي", 265);
            btnLogout = CreateMenuButton("تسجيل الخروج", 335);
            btnLogout.BackColor = Color.FromArgb(160, 50, 50);

            btnToggle.Click += BtnToggle_Click;
            btnHome.Click += (s, e) => OpenChildForm(new HomeForm());
            btnRates.Click += (s, e) => OpenChildForm(new RatesForm(manager));
            btnConvert.Click += (s, e) => OpenChildForm(new ConverterForm(manager));
            btnFav.Click += (s, e) => OpenChildForm(new FavoritesForm(manager, OpenConverterWithPair));
            btnHistory.Click += (s, e) => OpenChildForm(new HistoryForm(manager));
            btnLogout.Click += BtnLogout_Click;

            pnlSidebar.Controls.AddRange(new Control[] { btnToggle, btnHome, btnRates, btnConvert, btnFav, btnHistory, btnLogout });
            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
        }

        private Button CreateMenuButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Location = new Point(10, top),
                Width = 180,
                Height = 40,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(35, 85, 145),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter
            };
        }

        private void BtnToggle_Click(object sender, EventArgs e)
        {
            sidebarExpanded = !sidebarExpanded;
            pnlSidebar.Width = sidebarExpanded ? 200 : 60;
            btnHome.Visible = btnRates.Visible = btnConvert.Visible = btnFav.Visible = btnHistory.Visible = btnLogout.Visible = sidebarExpanded;
            btnToggle.Width = sidebarExpanded ? 180 : 40;
            btnToggle.Text = sidebarExpanded ? "☰  القائمة" : "☰";
        }

        private void OpenChildForm(Form child)
        {
            if (activeForm != null)
                activeForm.Close();

            activeForm = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(child);
            child.Show();
        }

        private void OpenConverterWithPair(string from, string to)
        {
            OpenChildForm(new ConverterForm(manager, from, to));
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            manager.ClearFavorites();
            IsLoggedOut = true;
            this.Close();
        }
    }
}
