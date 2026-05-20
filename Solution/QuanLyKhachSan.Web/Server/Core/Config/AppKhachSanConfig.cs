#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Vinahelp.Common.Configuration;

namespace QuanLyKhachSan.Server.Core.Config
{
    /// <summary>
    /// Cấu hình ứng dụng QuanLyKhachSan — đọc từ section "AppConfiguration" trong appsettings.json.
    /// </summary>
    public class AppKhachSanConfig : AppBaseConfiguration
    {
        public DbConfig KhachSanDb { get; set; } = new();
    }
}
