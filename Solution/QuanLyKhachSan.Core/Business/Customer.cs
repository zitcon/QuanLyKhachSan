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
    /// Business object wrapping CustomerEntity.
    /// Mọi truy xuất/ghi dữ liệu đều qua BackingEntity.
    /// </summary>
    public class Customer : BusinessEntity<CustomerEntity>
    {
        public ProviderFactory Providers { get; set; }
        public WriteLog Log => Providers.Log;

        public Customer(ProviderFactory providers, CustomerEntity entity) : base(entity)
        {
            Providers = providers;
        }

        // ⚠️ Đọc/ghi qua BackingEntity — KHÔNG định nghĩa field riêng
        public long   CustomerId  => BackingEntity.CustomerId;
        public string FullName    { get => BackingEntity.FullName;    set => BackingEntity.FullName = value; }
        public string PhoneNumber { get => BackingEntity.PhoneNumber; set => BackingEntity.PhoneNumber = value; }
        public string Email       { get => BackingEntity.Email;       set => BackingEntity.Email = value; }
        public string Idcard      { get => BackingEntity.Idcard;      set => BackingEntity.Idcard = value; }
        public string Address     { get => BackingEntity.Address;     set => BackingEntity.Address = value; }
    }
}
