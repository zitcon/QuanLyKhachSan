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
    /// Record DTO truyền thông tin phòng giữa Client ↔ Server.
    /// Map từ Room business object / RoomEntity.
    /// </summary>
    public class RoomRecord
    {
        public int     RoomId   { get; set; }
        public string  Name     { get; set; } = string.Empty;
        public decimal Price    { get; set; }
        public int     Capacity { get; set; }
    }
}
