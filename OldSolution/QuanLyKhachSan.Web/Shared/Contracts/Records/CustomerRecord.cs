#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

namespace QuanLyKhachSan.Shared.Contracts.Records
{
    /// <summary>
    /// Record DTO truyền thông tin khách hàng giữa Client ↔ Server.
    /// Map từ Customer business object / CustomerEntity.
    /// </summary>
    public class CustomerRecord
    {
        public long   CustomerId  { get; set; }
        public string FullName    { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email       { get; set; } = string.Empty;
        public string Idcard      { get; set; } = string.Empty;
        public string Address     { get; set; } = string.Empty;
    }
}
