namespace QuanLyKhachSan.Desktop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.Text = "Quản Lý Khách Sạn - Desktop App";
            this.WindowState = FormWindowState.Maximized;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                await webView21.EnsureCoreWebView2Async();

                webView21.Source = new Uri("http://localhost:5189");
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải hệ thống Quản Lý Khách Sạn.\n\n" +
                    "Vui lòng chạy QuanLyKhachSan.Server trước.\n\n" +
                    "Chi tiết lỗi: " + ex.Message,
                    "Lỗi WebView2",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}