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

using System;
using System.Collections.Generic;

namespace QuanLyKhachSan.Types
{
    public class DictionaryEnum
    {
        #region Public Methods

        public static string Translate(RoleType enumvalue)
        {
            var dictionary = BuildRoleTypeDataSource();
            if (dictionary.ContainsKey(enumvalue))
            {
                return dictionary[enumvalue];
            }
            return String.Empty;
        }

        public static string Translate(PermissionType enumvalue)
        {
            var dictionary = BuildPermissionTypeDataSource();
            if (dictionary.ContainsKey(enumvalue))
            {
                return dictionary[enumvalue];
            }
            return String.Empty;
        }

        public static Dictionary<PermissionType, string> GetPermissionTypeDataSources()
        {
            return BuildPermissionTypeDataSource();
        }

        #endregion

        #region Helper Methods

        private static Dictionary<RoleType, string> BuildRoleTypeDataSource()
        {
            var data = new Dictionary<RoleType, string>();
            data.Add(RoleType.Unknown, "");
            data.Add(RoleType.AdminSystem, "Quản trị hệ thống");
            return data;
        }

        private static Dictionary<PermissionType, string> BuildPermissionTypeDataSource()
        {
            var data = new Dictionary<PermissionType, string>();
            data.Add(PermissionType.Unknown, "Không xác định");
            return data;
        }

        #endregion
    }
}
