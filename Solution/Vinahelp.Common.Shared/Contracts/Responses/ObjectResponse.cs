#region Copyright Vinahelp 2010-2023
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

namespace Vinahelp.Common.Shared.Contracts.Responses
{
    public class ObjectResponse<T>
        where T : class
    {
        public ResultResponse Result { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public T Object { get; set; }


        public ObjectResponse()
        {
            Result = new ResultResponse();
        }
    }
}

