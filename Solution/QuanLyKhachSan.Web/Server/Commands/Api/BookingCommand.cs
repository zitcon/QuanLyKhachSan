#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Core.Business;
using QuanLyKhachSan.Server.Controllers.Api;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Booking;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Commands.Api
{
    public class BookingCommand : ApiCommandBase
    {
        public BookingCommand(BaseApiController baseController) : base(baseController) { }

        public ListResponse<BookingRecord> DanhSachDatPhong()
        {
            var response = new ListResponse<BookingRecord>();
            try
            {
                var col = Providers.Booking.GetAll(readOnly: true);
                var data = new List<BookingRecord>();
                foreach (var entity in col)
                {
                    var b = new Booking(Providers, entity);
                    data.Add(new BookingRecord
                    {
                        BookingId    = b.BookingId,
                        CustomerId   = b.CustomerId,
                        RoomId       = b.RoomId,
                        CheckInDate  = b.CheckInDate,
                        CheckOutDate = b.CheckOutDate,
                        // CustomerName/RoomName cần join riêng — để trống tạm
                    });
                }
                response.Data           = data;
                response.TotalRecord    = data.Count;
                response.Result.Success = true;
            }
            catch (Exception ex)
            {
                Log.Error(nameof(DanhSachDatPhong), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        public ResultResponse<BookingRecord> DatPhong(BookRoomRequest request)
        {
            var response = new ResultResponse<BookingRecord>();
            try
            {
                var booking = Providers.Booking.BookRoom(
                    request.CustomerId, request.RoomId,
                    request.CheckInDate, request.CheckOutDate);

                if (booking != null)
                {
                    response.Object = new BookingRecord
                    {
                        BookingId    = booking.BookingId,
                        CustomerId   = booking.CustomerId,
                        RoomId       = booking.RoomId,
                        CheckInDate  = booking.CheckInDate,
                        CheckOutDate = booking.CheckOutDate,
                    };
                    response.Result.Success = true;
                }
                else
                {
                    response.Result.Success = false;
                    response.Result.Message = "Phòng đã được đặt trong khoảng thời gian này.";
                }
            }
            catch (Exception ex)
            {
                Log.Error(nameof(DatPhong), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        public ResultResponse GopPhong(int sourceRoomId, int targetRoomId)
        {
            var response = new ResultResponse();
            try
            {
                var updated = Providers.Booking.MergeRoom(sourceRoomId, targetRoomId);
                response.Success = updated.Count > 0;
                response.Message = response.Success
                    ? $"Đã gộp {updated.Count} booking sang phòng {targetRoomId}."
                    : "Gộp phòng thất bại — phòng đích đã bị đặt.";
            }
            catch (Exception ex)
            {
                Log.Error(nameof(GopPhong), ex, LogType.ERROR);
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public ResultResponse<BookingRecord> TachPhong(long bookingId, int newRoomId)
        {
            var response = new ResultResponse<BookingRecord>();
            try
            {
                var booking = Providers.Booking.SplitRoom(bookingId, newRoomId);
                if (booking != null)
                {
                    response.Object = new BookingRecord
                    {
                        BookingId    = booking.BookingId,
                        CustomerId   = booking.CustomerId,
                        RoomId       = booking.RoomId,
                        CheckInDate  = booking.CheckInDate,
                        CheckOutDate = booking.CheckOutDate,
                    };
                    response.Result.Success = true;
                }
                else
                {
                    response.Result.Success = false;
                    response.Result.Message = "Phòng mới đã bị đặt hoặc booking không tồn tại.";
                }
            }
            catch (Exception ex)
            {
                Log.Error(nameof(TachPhong), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }
    }
}
