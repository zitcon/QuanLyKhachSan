#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.AspNetCore.Mvc;
using QuanLyKhachSan.Core.Providers;
using QuanLyKhachSan.Server.Commands.Api;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Booking;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Controllers.Api
{
    [ApiController]
    [Route("api/booking")]
    public class BookingController : BaseApiController
    {
        public BookingController(ProviderFactory providers, WriteLog log)
            : base(providers, log)
        {
        }


        /// <summary>
        /// GET api/booking/list
        /// Lấy danh sách các booking đang hoạt động.
        /// </summary>
        [HttpGet]
        [Route("list")]
        public ListResponse<BookingRecord> List()
        {
            var response = new ListResponse<BookingRecord>();
            try
            {
                var command = new ApiCommandFactory(this);
                response = command.Booking.List();
            }
            catch (Exception ex)
            {
                Log.Error(nameof(BookingController), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// POST api/booking/book
        /// Đặt phòng cho một khách hàng.
        /// </summary>
        [HttpPost]
        [Route("book")]
        public ObjectResponse<BookingRecord> BookRoom([FromBody] BookRoomRequest request)
        {
            var response = new ObjectResponse<BookingRecord>();
            try
            {
                var command = new ApiCommandFactory(this);
                response = command.Booking.BookRoom(request);
            }
            catch (Exception ex)
            {
                Log.Error(nameof(BookingController), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// POST api/booking/merge
        /// Gộp phòng: chuyển khách từ phòng nguồn sang phòng đích.
        /// </summary>
        [HttpPost]
        [Route("merge")]
        public ResultResponse MergeRoom([FromBody] MergeRoomRequest request)
        {
            var response = new ResultResponse();
            try
            {
                var command = new ApiCommandFactory(this);
                response = command.Booking.MergeRoom(request);
            }
            catch (Exception ex)
            {
                Log.Error(nameof(BookingController), ex, LogType.ERROR);
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// POST api/booking/split
        /// Tách phòng: chuyển một booking sang phòng mới.
        /// </summary>
        [HttpPost]
        [Route("split")]
        public ObjectResponse<BookingRecord> SplitRoom([FromBody] SplitRoomRequest request)
        {
            var response = new ObjectResponse<BookingRecord>();
            try
            {
                var command = new ApiCommandFactory(this);
                response = command.Booking.SplitRoom(request);
            }
            catch (Exception ex)
            {
                Log.Error(nameof(BookingController), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }
    }
}
