namespace QuanLyKhachSan.Client.Contracts.Records
{
    /// <summary>
    /// Record dữ liệu Khách Hàng dùng trong UI Client.
    /// </summary>
    public class KhachHangRecord
    {
        public int KhachHangId { get; set; }
        public string MaKH { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;
        public string DiaChi { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string SoDienThoai { get; set; } = string.Empty;
        public string QuocTich { get; set; } = "Việt Nam";
        public string LoaiGiayTo { get; set; } = "CCCD";
        public string SoGiayTo { get; set; } = string.Empty;

        public KhachHangRecord Clone() => (KhachHangRecord)MemberwiseClone();
    }
}
