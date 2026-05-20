#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

namespace QuanLyKhachSan.Shared.Contracts.Requests.Customer
{
    /// <summary>
    /// Request tìm kiếm khách hàng có phân trang.
    /// </summary>
    public class SearchCustomerRequest
    {
        public string SearchText { get; set; } = string.Empty;
        public int    PageIndex  { get; set; } = 1;
        public int    PageSize   { get; set; } = 20;
    }
}
