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
using System.Linq;

namespace QuanLyKhachSan.Types
{
    public class EnumList
    {
        public static List<ItemEnum<int>> ListPermissionTypes()
        {
            IEnumerable<PermissionType> list = Enum.GetValues(typeof(PermissionType)).Cast<PermissionType>();
            var result = new List<ItemEnum<int>>();
            foreach (var item in list)
            {
                result.Add(new ItemEnum<int>((int)item, item.ToFriendString()));
            }
            return result;
        }

        public static List<ItemEnum<int>> ListRoleTypes()
        {
            IEnumerable<RoleType> list = Enum.GetValues(typeof(RoleType)).Cast<RoleType>();
            var result = new List<ItemEnum<int>>();
            foreach (var item in list)
            {
                result.Add(new ItemEnum<int>((int)item, item.ToFriendString()));
            }
            return result;
        }
    }

    public class ItemEnum<T>
    {
        public ItemEnum(T value, string text)
        {
            Value = value;
            Text = text;
        }
        public T Value { get; set; }
        public string Text { get; set; }
    }
}
