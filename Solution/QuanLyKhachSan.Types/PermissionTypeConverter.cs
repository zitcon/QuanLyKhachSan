#region Copyright Vinahelp 2010-2026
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

using Common.TypeConverters.Generics;

namespace QuanLyKhachSan.Types
{
    public class PermissionTypeConverter : GenericInt16TypeConverter<PermissionType>
    {
        protected override PermissionType GetDefaultReference()
        {
            return PermissionType.Unknown;
        }
    }
}
