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
    /// Business object wrapping RoomEntity.
    /// Mọi truy xuất/ghi dữ liệu đều qua BackingEntity.
    /// </summary>
    public class Room : BusinessEntity<RoomEntity>
    {
        public ProviderFactory Providers { get; set; }
        public WriteLog Log => Providers.Log;

        public Room(ProviderFactory providers, RoomEntity entity) : base(entity)
        {
            Providers = providers;
        }

        // ⚠️ Đọc/ghi qua BackingEntity — KHÔNG định nghĩa field riêng
        public int     RoomId   => BackingEntity.RoomId;
        public string  Name     { get => BackingEntity.Name;     set => BackingEntity.Name = value; }
        public decimal Price    { get => BackingEntity.Price;    set => BackingEntity.Price = value; }
        public int     Capacity { get => BackingEntity.Capacity; set => BackingEntity.Capacity = value; }
    }
}
