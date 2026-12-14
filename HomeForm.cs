using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public class HomeForm : Form
    {
        public HomeForm()
        {
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 11F);

            Label lblWelcome = new Label
            {
                Text = "مرحباً بك في نظام تحويل العملات",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 140),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 100
            };

            Label lblDesc = new Label
            {
                Text = "إدارة أسعار الصرف اليومية، تحويل العملات، حفظ الأزواج المفضلة، وتحليل الأسعار تاريخياً مقابل الدولار الأمريكي.

اختر إحدى الوظائف من القائمة الجانبية للبدء.",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.DimGray,
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Fill,
                Padding = new Padding(30, 20, 30, 20)
            };

            this.Controls.Add(lblDesc);
            this.Controls.Add(lblWelcome);
        }
    }
}
