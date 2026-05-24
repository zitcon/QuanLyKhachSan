namespace QuanLyKhachSan.Client.Contracts.Records
{
    /// <summary>
    /// Record dữ liệu Phòng dùng trong UI Client.
    /// </summary>
    public class PhongRecord
    {
        public int PhongId { get; set; }
        public string MaPhong { get; set; } = string.Empty;
        public string TenPhong { get; set; } = string.Empty;
        public string LoaiPhong { get; set; } = string.Empty;
        public decimal GiaTheoGio { get; set; }
        public decimal GiaTheoNgay { get; set; }
        public decimal GiaQuaDem { get; set; }
        public int SucChuaToiDa { get; set; } = 2;
        public string MoTa { get; set; } = string.Empty;
        public string TrangThai { get; set; } = "Trống";

        public PhongRecord Clone() => (PhongRecord)MemberwiseClone();
    }
}
