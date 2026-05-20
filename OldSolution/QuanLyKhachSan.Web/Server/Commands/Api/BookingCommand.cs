#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Core.Data.CollectionClasses;
using QuanLyKhachSan.Core.Data.EntityClasses;
using QuanLyKhachSan.Core.Data.HelperClasses;
using QuanLyKhachSan.Server.Controllers.Api;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Booking;
using QuanLyKhachSan.Shared.Contracts.Responses;
using SD.LLBLGen.Pro.ORMSupportClasses;
using System.Data;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Commands.Api
{
    /// <summary>
    /// Command xử lý nghiệp vụ Đặt Phòng (Booking).
    /// Gọi BookingProvider và kết hợp Customer + Room entity để trả về BookingRecord đầy đủ.
    /// </summary>
    public class BookingCommand : ApiCommandBase
    {
        #region Constructor

        public BookingCommand(BaseApiController baseController) : base(baseController)
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// Lấy danh sách các booking đang hoạt động (CheckOutDate >= hôm nay).
        /// Kết hợp thêm thông tin Customer + Room.
        /// </summary>
        public ListResponse<BookingRecord> List()
        {
            var response = new ListResponse<BookingRecord>();
            try
            {
                var bookingCollection = GetActiveBookings();
                response.Data = bookingCollection.Select(ToRecord).ToList();
                response.TotalRecord = response.Data.Count;
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(BookingCommand), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Đặt phòng cho khách hàng.
        /// Kiểm tra phòng còn trống trước khi tạo booking.
        /// </summary>
        public ObjectResponse<BookingRecord> BookRoom(BookRoomRequest request)
        {
            var response = new ObjectResponse<BookingRecord>();
            try
            {
                var booking = Providers.Booking.BookRoom(
                    request.CustomerId,
                    request.RoomId,
                    request.CheckInDate,
                    request.CheckOutDate);

                if (booking == null)
                {
                    response.Result.Success = false;
                    response.Result.Message = "Không thể đặt phòng. Phòng đã được đặt trong khoảng thời gian này.";
                    return response;
                }
                response.Data = ToRecord(booking.BackingEntity);
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(BookingCommand), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Gộp phòng: chuyển toàn bộ khách từ phòng nguồn sang phòng đích.
        /// </summary>
        public ResultResponse MergeRoom(MergeRoomRequest request)
        {
            var response = new ResultResponse();
            try
            {
                var updatedBookings = Providers.Booking.MergeRoom(request.SourceRoomId, request.TargetRoomId);
                if (!updatedBookings.Any())
                {
                    response.Message = "Không có booking nào được gộp (phòng nguồn trống hoặc phòng đích đã bị chiếm).";
                }
                else
                {
                    response.Message = $"Đã gộp {updatedBookings.Count} booking sang phòng đích.";
                }
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(BookingCommand), ex, LogType.ERROR);
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Tách phòng: chuyển một booking cụ thể sang phòng mới.
        /// </summary>
        public ObjectResponse<BookingRecord> SplitRoom(SplitRoomRequest request)
        {
            var response = new ObjectResponse<BookingRecord>();
            try
            {
                var newBooking = Providers.Booking.SplitRoom(request.BookingId, request.NewRoomId);
                if (newBooking == null)
                {
                    response.Result.Success = false;
                    response.Result.Message = "Tách phòng thất bại. Phòng mới đã có người ở hoặc booking không tồn tại.";
                    return response;
                }
                response.Data = ToRecord(newBooking.BackingEntity);
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(BookingCommand), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        #endregion


        #region Private Helpers

        /// <summary>
        /// Lấy danh sách booking đang hoạt động (CheckOutDate >= hôm nay).
        /// </summary>
        private BookingCollection GetActiveBookings()
        {
            var filters = new PredicateExpression();
            filters.AddWithAnd(BookingFields.CheckOutDate >= DateTime.Today);

            var sorter = new SortExpression();
            sorter.Add(BookingFields.CheckInDate | SortOperator.Ascending);

            var collection = new BookingCollection();
            using (var tran = new Transaction(IsolationLevel.ReadUncommitted, "LIST-ACTIVE-BOOKINGS"))
            {
                collection.Transaction = tran;
                collection.GetMulti(filters, 0, sorter);
                collection.Transaction = null;
            }
            return collection;
        }

        /// <summary>
        /// Map BookingEntity → BookingRecord (kết hợp thông tin Customer + Room).
        /// </summary>
        private BookingRecord ToRecord(BookingEntity e)
        {
            var record = new BookingRecord
            {
                BookingId    = e.BookingId,
                CustomerId   = e.CustomerId,
                RoomId       = e.RoomId,
                CheckInDate  = e.CheckInDate,
                CheckOutDate = e.CheckOutDate,
            };

            // Lấy thêm thông tin Customer
            try
            {
                var customerEntity = new CustomerEntity();
                if (customerEntity.FetchUsingPK(e.CustomerId))
                {
                    record.CustomerName  = customerEntity.FullName    ?? string.Empty;
                    record.CustomerPhone = customerEntity.PhoneNumber  ?? string.Empty;
                }
            }
            catch { /* bỏ qua nếu lỗi join */ }

            // Lấy thêm thông tin Room
            try
            {
                var roomEntity = new RoomEntity();
                if (roomEntity.FetchUsingPK(e.RoomId))
                {
                    record.RoomName  = roomEntity.Name  ?? string.Empty;
                    record.RoomPrice = roomEntity.Price;
                }
            }
            catch { /* bỏ qua nếu lỗi join */ }

            return record;
        }

        #endregion
    }
}
