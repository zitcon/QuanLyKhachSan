#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Core.Data.EntityClasses;
using QuanLyKhachSan.Server.Controllers.Api;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Common;
using QuanLyKhachSan.Shared.Contracts.Requests.Customer;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Commands.Api
{
    /// <summary>
    /// Command xử lý nghiệp vụ Khách Hàng (CRUD).
    /// Gọi trực tiếp CustomerProvider và CustomerEntity của Core.
    /// </summary>
    public class CustomerCommand : ApiCommandBase
    {
        #region Constructor

        public CustomerCommand(BaseApiController baseController) : base(baseController)
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// Tìm kiếm khách hàng có phân trang.
        /// </summary>
        public ListResponse<CustomerRecord> Search(SearchCustomerRequest request)
        {
            var response = new ListResponse<CustomerRecord>();
            try
            {
                int totalRecord;
                var collection = Providers.Customer.Search(
                    readOnly:    true,
                    searchText:  request.SearchText,
                    pageIndex:   request.PageIndex,
                    pageSize:    request.PageSize,
                    totalRecord: out totalRecord);

                response.TotalRecord = totalRecord;
                response.PageIndex   = request.PageIndex;
                response.PageSize    = request.PageSize;
                response.Data        = collection.Select(ToRecord).ToList();
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(CustomerCommand), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Thêm mới hoặc cập nhật thông tin khách hàng.
        /// CustomerId = 0 → thêm mới; CustomerId > 0 → cập nhật.
        /// </summary>
        public ObjectResponse<CustomerRecord> Save(SaveCustomerRequest request)
        {
            var response = new ObjectResponse<CustomerRecord>();
            try
            {
                if (request.CustomerId == 0)
                {
                    // Thêm mới
                    var customer = Providers.Customer.CreateCustomer(
                        request.FullName,
                        request.PhoneNumber,
                        request.Email,
                        request.Idcard,
                        request.Address);

                    if (customer == null)
                    {
                        response.Result.Success = false;
                        response.Result.Message = "Không thể tạo khách hàng mới.";
                        return response;
                    }
                    response.Data = ToRecord(customer.BackingEntity);
                }
                else
                {
                    // Cập nhật
                    var entity = new CustomerEntity();
                    bool found = entity.FetchUsingPK(request.CustomerId);
                    if (!found)
                    {
                        response.Result.Success = false;
                        response.Result.Message = $"Không tìm thấy khách hàng ID={request.CustomerId}.";
                        return response;
                    }

                    entity.FullName    = request.FullName;
                    entity.PhoneNumber = request.PhoneNumber;
                    entity.Email       = request.Email;
                    entity.Idcard      = request.Idcard;
                    entity.Address     = request.Address;

                    if (!entity.Save())
                    {
                        response.Result.Success = false;
                        response.Result.Message = "Lưu thông tin khách hàng thất bại.";
                        return response;
                    }
                    response.Data = ToRecord(entity);
                }
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(CustomerCommand), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Xóa khách hàng theo ID.
        /// </summary>
        public ResultResponse Delete(DeleteItemRequest request)
        {
            var response = new ResultResponse();
            try
            {
                var entity = new CustomerEntity();
                bool found = entity.FetchUsingPK(request.ItemId);
                if (!found)
                {
                    response.Success = false;
                    response.Message = $"Không tìm thấy khách hàng ID={request.ItemId}.";
                    return response;
                }
                if (!entity.Delete())
                {
                    response.Success = false;
                    response.Message = "Xóa khách hàng thất bại.";
                }
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(CustomerCommand), ex, LogType.ERROR);
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        #endregion


        #region Private Helpers

        private static CustomerRecord ToRecord(CustomerEntity e) => new CustomerRecord
        {
            CustomerId  = e.CustomerId,
            FullName    = e.FullName    ?? string.Empty,
            PhoneNumber = e.PhoneNumber ?? string.Empty,
            Email       = e.Email       ?? string.Empty,
            Idcard      = e.Idcard      ?? string.Empty,
            Address     = e.Address     ?? string.Empty,
        };

        #endregion
    }
}
