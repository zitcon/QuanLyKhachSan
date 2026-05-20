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
using QuanLyKhachSan.Shared.Contracts.Requests.Common;
using QuanLyKhachSan.Shared.Contracts.Requests.Customer;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Controllers.Api
{
    [ApiController]
    [Route("api/customer")]
    public class CustomerController : BaseApiController
    {
        public CustomerController(ProviderFactory providers, WriteLog log)
            : base(providers, log)
        {
        }


        /// <summary>
        /// GET api/customer/search?search-text=&amp;page=1&amp;page-size=20
        /// Tìm kiếm khách hàng có phân trang.
        /// </summary>
        [HttpGet]
        [Route("search")]
        public ListResponse<CustomerRecord> Search(
            [FromQuery(Name = "search-text")] string searchText = "",
            [FromQuery(Name = "page")]        int    pageIndex  = 1,
            [FromQuery(Name = "page-size")]   int    pageSize   = 20)
        {
            var response = new ListResponse<CustomerRecord>();
            try
            {
                var command = new ApiCommandFactory(this);
                var request = new SearchCustomerRequest
                {
                    SearchText = searchText ?? string.Empty,
                    PageIndex  = pageIndex,
                    PageSize   = pageSize,
                };
                response = command.Customer.Search(request);
            }
            catch (Exception ex)
            {
                Log.Error(nameof(CustomerController), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// POST api/customer/save
        /// Thêm mới (CustomerId=0) hoặc cập nhật (CustomerId>0) khách hàng.
        /// </summary>
        [HttpPost]
        [Route("save")]
        public ObjectResponse<CustomerRecord> Save([FromBody] SaveCustomerRequest request)
        {
            var response = new ObjectResponse<CustomerRecord>();
            try
            {
                var command = new ApiCommandFactory(this);
                response = command.Customer.Save(request);
            }
            catch (Exception ex)
            {
                Log.Error(nameof(CustomerController), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// POST api/customer/delete
        /// Xóa khách hàng theo ItemId.
        /// </summary>
        [HttpPost]
        [Route("delete")]
        public ResultResponse Delete([FromBody] DeleteItemRequest request)
        {
            var response = new ResultResponse();
            try
            {
                var command = new ApiCommandFactory(this);
                response = command.Customer.Delete(request);
            }
            catch (Exception ex)
            {
                Log.Error(nameof(CustomerController), ex, LogType.ERROR);
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}
