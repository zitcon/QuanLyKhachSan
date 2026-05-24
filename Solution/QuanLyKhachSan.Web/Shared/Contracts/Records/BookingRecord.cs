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
    /// Record DTO truyền thông tin đặt phòng giữa Client ↔ Server.
    /// Map từ Booking business object / BookingEntity (kết hợp thêm thông tin Customer + Room).
    /// </summary>
    public class BookingRecord
    {
        public long     BookingId       { get; set; }
        public long     CustomerId      { get; set; }
        public int      RoomId         { get; set; }
        public DateTime CheckInDate    { get; set; }
        public DateTime CheckOutDate   { get; set; }

        // Thông tin mở rộng (join từ Customer + Room)
        public string   CustomerName   { get; set; } = string.Empty;
        public string   CustomerPhone  { get; set; } = string.Empty;
        public string   RoomName       { get; set; } = string.Empty;
        public decimal  RoomPrice      { get; set; }
    }
}
