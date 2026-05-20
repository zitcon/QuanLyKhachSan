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


namespace Vinahelp.Common.Shared.Contracts.Responses
{
    public class BoolResponse
    {
        public ResultResponse Result { get; set; }

        public bool Value { get; set; }

        public BoolResponse()
        {
            Result = new ResultResponse();
        }
    }
}

