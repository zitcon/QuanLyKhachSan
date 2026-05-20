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
    /// Request thêm mới hoặc cập nhật thông tin khách hàng.
    /// Nếu CustomerId = 0 → thêm mới. Nếu CustomerId > 0 → cập nhật.
    /// </summary>
    public class SaveCustomerRequest
    {
        public long   CustomerId  { get; set; } = 0;
        public string FullName    { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email       { get; set; } = string.Empty;
        public string Idcard      { get; set; } = string.Empty;
        public string Address     { get; set; } = string.Empty;
    }
}
