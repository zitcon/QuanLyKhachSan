#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

namespace QuanLyKhachSan.Shared.Contracts.Responses
{
    /// <summary>
    /// Kết quả trả về cơ bản: thành công / thất bại + thông điệp lỗi.
    /// </summary>
    public class ResultResponse
    {
        public bool    Success   { get; set; } = true;
        public string  Message   { get; set; } = string.Empty;
        public int     ErrorCode { get; set; } = 0;
    }

    /// <summary>
    /// Kết quả trả về kèm object data.
    /// </summary>
    public class ResultResponse<T>
    {
        public ResultResponse Result { get; set; } = new();
        public T?             Object { get; set; }
    }
}
