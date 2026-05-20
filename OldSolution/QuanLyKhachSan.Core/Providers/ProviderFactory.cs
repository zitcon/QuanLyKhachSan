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

using Microsoft.Extensions.Caching.Memory;
using Vinahelp.Common.Configuration;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Core.Providers
{
    /// <summary>
    /// Factory cung cấp tất cả Provider của solution QuanLyKhachSan.
    /// Được inject vào các Command/Controller ở tầng Server thông qua DI.
    /// </summary>
    public class ProviderFactory
    {
        #region Properties

        public WriteLog Log { get; set; }

        public MemoryCache MemoryCache { get; set; }

        public IAppBaseConfiguration AppConfig { get; set; }

        // ── Providers ──────────────────────────────────────────────────────────

        public CustomerProvider Customer
        {
            get { return new CustomerProvider(this); }
        }

        public RoomProvider Room
        {
            get { return new RoomProvider(this); }
        }

        public BookingProvider Booking
        {
            get { return new BookingProvider(this); }
        }

        #endregion


        #region Constructor

        public ProviderFactory(IAppBaseConfiguration config, MemoryCache memoryCache, WriteLog log)
        {
            AppConfig   = config;
            MemoryCache = memoryCache;
            Log         = log;
        }

        #endregion
    }
}
