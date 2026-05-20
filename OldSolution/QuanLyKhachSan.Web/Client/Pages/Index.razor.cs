namespace QuanLyKhachSan.Client.Pages
{
    public partial class Index
    {
        #region Properties

        private int _tongKhachHang = 3;
        private int _tongPhong = 5;
        private int _khachDangO = 2;

        #endregion



        #region Override Methods

        protected override void OnInitialized()
        {
            // TODO: Gọi provider để lấy thống kê thực từ API
        }

        #endregion
    }
}
