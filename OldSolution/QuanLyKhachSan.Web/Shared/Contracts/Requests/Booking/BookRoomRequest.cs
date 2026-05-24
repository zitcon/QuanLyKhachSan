#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

namespace QuanLyKhachSan.Shared.Contracts.Requests.Booking
{
    /// <summary>
    /// Request đặt phòng cho một khách hàng.
    /// </summary>
    public class BookRoomRequest
    {
        public long     CustomerId   { get; set; }
        public int      RoomId       { get; set; }
        public DateTime CheckInDate  { get; set; }
        public DateTime CheckOutDate { get; set; }
    }
}
