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
    /// Request gộp phòng: chuyển toàn bộ khách từ phòng nguồn sang phòng đích.
    /// </summary>
    public class MergeRoomRequest
    {
        public int SourceRoomId { get; set; }
        public int TargetRoomId { get; set; }
    }
}
