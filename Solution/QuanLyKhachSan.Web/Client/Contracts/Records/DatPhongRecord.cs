namespace QuanLyKhachSan.Client.Contracts.Records
{
    /// <summary>
    /// Record dữ liệu Đặt Phòng — khách đang lưu trú.
    /// </summary>
    public class DatPhongRecord
    {
        public int DatPhongId { get; set; }
        public KhachHangRecord? KhachHang { get; set; }
        public PhongRecord? Phong { get; set; }
        public DateTime NgayNhanPhong { get; set; }
        public DateTime? NgayTraPhong { get; set; }
        public string CheDoDat { get; set; } = "Theo ngày"; // Theo giờ / Theo ngày / Qua đêm
        public string TrangThai { get; set; } = "Đang ở";  // Đang ở / Đã đặt trước / Đã trả
        public decimal TongTien { get; set; }
    }
}
