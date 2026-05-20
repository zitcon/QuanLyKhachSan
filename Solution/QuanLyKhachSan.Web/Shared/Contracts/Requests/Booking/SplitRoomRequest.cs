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
    /// Request tách phòng: chuyển một booking sang phòng mới.
    /// </summary>
    public class SplitRoomRequest
    {
        public long BookingId  { get; set; }
        public int  NewRoomId  { get; set; }
    }
}
