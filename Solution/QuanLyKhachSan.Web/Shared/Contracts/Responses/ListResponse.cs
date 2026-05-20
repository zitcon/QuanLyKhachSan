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
    /// Response trả về danh sách T có phân trang.
    /// </summary>
    public class ListResponse<T>
    {
        public ResultResponse Result      { get; set; } = new ResultResponse();
        public List<T>        Data        { get; set; } = new List<T>();
        public int            TotalRecord { get; set; } = 0;
        public int            PageIndex   { get; set; } = 1;
        public int            PageSize    { get; set; } = 20;
    }
}
