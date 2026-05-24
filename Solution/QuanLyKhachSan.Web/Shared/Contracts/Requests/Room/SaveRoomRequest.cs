#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

namespace QuanLyKhachSan.Shared.Contracts.Requests.Room
{
    /// <summary>
    /// Request thêm mới hoặc cập nhật thông tin phòng.
    /// Nếu RoomId = 0 → thêm mới. Nếu RoomId > 0 → cập nhật.
    /// </summary>
    public class SaveRoomRequest
    {
        public int     RoomId   { get; set; } = 0;
        public string  Name     { get; set; } = string.Empty;
        public decimal Price    { get; set; }
        public int     Capacity { get; set; }
    }
}
