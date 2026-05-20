#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
// ===================================================================================
// Tất cả các quyền được bảo lưu. Cấm sao chép toàn bộ hoặc một phần bằng phương tiện
// điện tử, cơ khí hoặc bất kỳ hình thức sao chép nào khác mà chưa có sự chấp nhận
// của chủ sở hữu quyền tác giả.
//
#endregion

using QuanLyKhachSan.Core.Data.EntityClasses;
using QuanLyKhachSan.Core.Providers;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Core.Business
{
    /// <summary>
    /// Business object wrapping BookingEntity.
    /// Mọi truy xuất/ghi dữ liệu đều qua BackingEntity.
    /// </summary>
    public class Booking : BusinessEntity<BookingEntity>
    {
        public ProviderFactory Providers { get; set; }
        public WriteLog Log => Providers.Log;

        public Booking(ProviderFactory providers, BookingEntity entity) : base(entity)
        {
            Providers = providers;
        }

        // ⚠️ Đọc/ghi qua BackingEntity — KHÔNG định nghĩa field riêng
        public long     BookingId    => BackingEntity.BookingId;
        public long     CustomerId   { get => BackingEntity.CustomerId;   set => BackingEntity.CustomerId = value; }
        public int      RoomId       { get => BackingEntity.RoomId;       set => BackingEntity.RoomId = value; }
        public DateTime CheckInDate  { get => BackingEntity.CheckInDate;  set => BackingEntity.CheckInDate = value; }
        public DateTime CheckOutDate { get => BackingEntity.CheckOutDate; set => BackingEntity.CheckOutDate = value; }
    }
}
