using QuanLyKhachSan.Shared.Contracts.Records;

namespace QuanLyKhachSan.Client.Contracts
{
    /// <summary>
    /// Argument truyền qua EventCallback giữa Modal và trang cha.
    /// Pattern chuẩn GCS — dùng chung cho mọi Modal trong Client.
    /// Sử dụng Records từ Shared project (CustomerRecord, RoomRecord).
    /// </summary>
    public class CallBackArgument
    {
        public CustomerRecord? KhachHang { get; set; }
        public RoomRecord?     Phong     { get; set; }
    }
}
