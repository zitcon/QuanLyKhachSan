#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using System.Data;
using QuanLyKhachSan.Core.Business;
using QuanLyKhachSan.Core.Data.CollectionClasses;
using QuanLyKhachSan.Core.Data.EntityClasses;
using QuanLyKhachSan.Core.Data.HelperClasses;
using SD.LLBLGen.Pro.ORMSupportClasses;

namespace QuanLyKhachSan.Core.Providers
{
    /// <summary>
    /// Provider xử lý nghiệp vụ đặt phòng (Booking).
    /// Hỗ trợ: Book, Merge (gộp phòng), Split (tách phòng).
    /// </summary>
    public class BookingProvider : ProviderBase
    {
        #region Constructor

        public BookingProvider(ProviderFactory providers) : base(providers)
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// Đặt phòng cho khách hàng.
        /// Kiểm tra phòng còn trống trước khi tạo booking mới.
        /// </summary>
        /// <param name="customerId">ID khách hàng</param>
        /// <param name="roomId">ID phòng muốn đặt</param>
        /// <param name="checkInDate">Ngày nhận phòng</param>
        /// <param name="checkOutDate">Ngày trả phòng</param>
        /// <returns>Business object Booking vừa tạo, hoặc null nếu phòng đã được đặt / thất bại</returns>
        public Booking BookRoom(long customerId, int roomId, DateTime checkInDate, DateTime checkOutDate)
        {
            // Kiểm tra phòng còn trống trong khoảng thời gian yêu cầu
            if (IsRoomOccupied(roomId, checkInDate, checkOutDate, excludeBookingId: null))
            {
                Log.Error($"BookRoom: Phòng {roomId} đã được đặt trong khoảng {checkInDate:dd/MM/yyyy} – {checkOutDate:dd/MM/yyyy}.");
                return null;
            }

            var entity = new BookingEntity
            {
                CustomerId   = customerId,
                RoomId       = roomId,
                CheckInDate  = checkInDate,
                CheckOutDate = checkOutDate
            };

            if (entity.Save())
            {
                return new Booking(Providers, entity);
            }

            return null;
        }

        /// <summary>
        /// Gộp phòng: chuyển toàn bộ khách từ phòng nguồn sang phòng đích.
        /// Cập nhật tất cả booking đang hoạt động của phòng nguồn sang phòng đích.
        /// Phòng đích phải còn trống (không có booking nào trùng thời gian với phòng nguồn).
        /// </summary>
        /// <param name="sourceRoomId">ID phòng nguồn (phòng cần gộp)</param>
        /// <param name="targetRoomId">ID phòng đích (phòng nhận khách)</param>
        /// <returns>Danh sách Booking đã được cập nhật sang phòng đích; rỗng nếu không có booking nào hoặc thất bại</returns>
        public List<Booking> MergeRoom(int sourceRoomId, int targetRoomId)
        {
            // Lấy tất cả booking hiện tại của phòng nguồn
            var sourceBookings = GetActiveBookingsByRoom(sourceRoomId);

            var updatedBookings = new List<Booking>();

            foreach (BookingEntity entity in sourceBookings)
            {
                // Kiểm tra phòng đích có trống trong khoảng thời gian của từng booking không
                if (IsRoomOccupied(targetRoomId, entity.CheckInDate, entity.CheckOutDate, excludeBookingId: null))
                {
                    Log.Error($"MergeRoom: Phòng đích {targetRoomId} đã bị chiếm trong khoảng {entity.CheckInDate:dd/MM/yyyy} – {entity.CheckOutDate:dd/MM/yyyy}. Bỏ qua booking {entity.BookingId}.");
                    continue;
                }

                entity.RoomId = targetRoomId;
                if (entity.Save())
                {
                    updatedBookings.Add(new Booking(Providers, entity));
                }
            }

            return updatedBookings;
        }

        /// <summary>
        /// Tách phòng: chuyển khách của một booking cụ thể sang phòng mới.
        /// Booking gốc vẫn giữ nguyên phòng cũ, một booking mới được tạo cho phòng mới.
        /// Phòng mới phải còn trống trong cùng khoảng thời gian.
        /// </summary>
        /// <param name="bookingId">ID booking cần tách</param>
        /// <param name="newRoomId">ID phòng mới muốn chuyển sang</param>
        /// <returns>Booking mới vừa tạo cho phòng mới; null nếu phòng mới đã được đặt hoặc booking gốc không tồn tại</returns>
        public Booking SplitRoom(long bookingId, int newRoomId)
        {
            // Lấy booking gốc
            var originalBooking = RetrieveBooking(readOnly: false, bookingId: bookingId);
            if (originalBooking == null)
            {
                Log.Error($"SplitRoom: Không tìm thấy booking {bookingId}.");
                return null;
            }

            // Kiểm tra phòng mới có trống không
            if (IsRoomOccupied(newRoomId, originalBooking.CheckInDate, originalBooking.CheckOutDate, excludeBookingId: null))
            {
                Log.Error($"SplitRoom: Phòng {newRoomId} đã được đặt trong khoảng {originalBooking.CheckInDate:dd/MM/yyyy} – {originalBooking.CheckOutDate:dd/MM/yyyy}.");
                return null;
            }

            // Tạo booking mới cho phòng mới (cùng khách hàng, cùng thời gian)
            var newEntity = new BookingEntity
            {
                CustomerId   = originalBooking.CustomerId,
                RoomId       = newRoomId,
                CheckInDate  = originalBooking.CheckInDate,
                CheckOutDate = originalBooking.CheckOutDate,
            };

            if (newEntity.Save())
            {
                return new Booking(Providers, newEntity);
            }

            return null;
        }

        #endregion


        #region Private Helpers

        /// <summary>
        /// Kiểm tra phòng có đang được đặt trong khoảng thời gian [checkIn, checkOut] không.
        /// Có thể loại trừ một bookingId cụ thể (khi cập nhật booking đó).
        /// </summary>
        private bool IsRoomOccupied(int roomId, DateTime checkIn, DateTime checkOut, long? excludeBookingId)
        {
            var filters = new PredicateExpression();
            filters.AddWithAnd(BookingFields.RoomId == roomId);
            filters.AddWithAnd(BookingFields.CheckInDate < checkOut);
            filters.AddWithAnd(BookingFields.CheckOutDate > checkIn);

            if (excludeBookingId.HasValue)
            {
                filters.AddWithAnd(BookingFields.BookingId != excludeBookingId.Value);
            }

            var col = new BookingCollection();
            using (var tran = new Transaction(IsolationLevel.ReadUncommitted, TransactionName))
            {
                col.Transaction = tran;
                col.GetMulti(filters, 1);
                col.Transaction = null;
            }

            return col.Count > 0;
        }

        /// <summary>
        /// Lấy danh sách booking đang hoạt động (CheckOutDate >= hôm nay) theo phòng.
        /// </summary>
        private BookingCollection GetActiveBookingsByRoom(int roomId)
        {
            var filters = new PredicateExpression();
            filters.AddWithAnd(BookingFields.RoomId == roomId);
            filters.AddWithAnd(BookingFields.CheckOutDate >= DateTime.Today);

            var col = new BookingCollection();
            using (var tran = new Transaction(IsolationLevel.ReadUncommitted, TransactionName))
            {
                col.Transaction = tran;
                col.GetMulti(filters);
                col.Transaction = null;
            }

            return col;
        }

        /// <summary>
        /// Lấy booking theo ID.
        /// </summary>
        private Booking RetrieveBooking(bool readOnly, long bookingId)
        {
            var entity = new BookingEntity();
            bool found = entity.FetchUsingPK(bookingId);
            return found ? new Booking(Providers, entity) : null;
        }

        #endregion

        #region Public Lookup

        /// <summary>Lấy toàn bộ danh sách Booking (không phân trang).</summary>
        public BookingCollection GetAll(bool readOnly)
        {
            var col = new BookingCollection();
            if (readOnly)
            {
                using (var tran = new Transaction(IsolationLevel.ReadUncommitted, TransactionName))
                {
                    col.Transaction = tran;
                    col.GetMulti(null);
                    col.Transaction = null;
                }
            }
            else
            {
                col.GetMulti(null);
            }
            return col;
        }

        #endregion
    }
}
