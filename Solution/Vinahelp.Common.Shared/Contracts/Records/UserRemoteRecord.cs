#region Copyright Vinahelp 2010-2025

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

using Newtonsoft.Json;

namespace Vinahelp.Common.Shared.Contracts.Records
{
    public class UserRemoteRecord
    {
        #region Public Properties

        public long UserIdentifier { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Token { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DepartmentRemoteRecord Department { get; set; }

        #endregion

        #region Constructor

        public UserRemoteRecord()
        {
        }

        #endregion
    }
}
