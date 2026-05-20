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
using QuanLyKhachSan.Shared.Contracts.Requests.Customer;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Commands.Api
{
    public class CustomerCommand : ApiCommandBase
    {
        public CustomerCommand(BaseApiController baseController) : base(baseController) { }

        public ListResponse<CustomerRecord> DanhSachKhachHang(string? text, int pageIndex, int pageSize)
        {
            var response = new ListResponse<CustomerRecord>();
            try
            {
                if (pageIndex <= 0) pageIndex = 1;
                if (pageSize > 100) pageSize = 100;

                var col = Providers.Customer.Search(true, text, pageIndex, pageSize, out int total);
                var data = new List<CustomerRecord>();
                foreach (var entity in col)
                {
                    var c = new Customer(Providers, entity);
                    data.Add(new CustomerRecord
                    {
                        CustomerId  = c.CustomerId,
                        FullName    = c.FullName,
                        PhoneNumber = c.PhoneNumber,
                        Email       = c.Email,
                        Address     = c.Address,
                        Idcard      = c.Idcard,
                    });
                }
                response.Data           = data;
                response.TotalRecord    = total;
                response.PageIndex      = pageIndex;
                response.PageSize       = pageSize;
                response.Result.Success = true;
            }
            catch (Exception ex)
            {
                Log.Error(nameof(DanhSachKhachHang), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        public ResultResponse<CustomerRecord> LuuKhachHang(SaveCustomerRequest request)
        {
            var response = new ResultResponse<CustomerRecord>();
            try
            {
                Customer customer;

                if (request.CustomerId == 0)
                {
                    // Thêm mới — gọi CreateCustomer
                    customer = Providers.Customer.CreateCustomer(
                        request.FullName, request.PhoneNumber, request.Email,
                        request.Idcard, request.Address);
                }
                else
                {
                    // Cập nhật — lấy bằng GetById rồi lưu
                    customer = Providers.Customer.GetById(request.CustomerId);
                    if (customer == null)
                    {
                        response.Result.Success = false;
                        response.Result.Message = "Không tìm thấy khách hàng.";
                        return response;
                    }
                    customer.FullName    = request.FullName;
                    customer.PhoneNumber = request.PhoneNumber;
                    customer.Email       = request.Email;
                    customer.Address     = request.Address;
                    customer.Idcard      = request.Idcard;
                    customer.Save();
                }

                if (customer != null)
                {
                    response.Object = new CustomerRecord
                    {
                        CustomerId  = customer.CustomerId,
                        FullName    = customer.FullName,
                        PhoneNumber = customer.PhoneNumber,
                        Email       = customer.Email,
                        Address     = customer.Address,
                        Idcard      = customer.Idcard,
                    };
                    response.Result.Success = true;
                }
                else
                {
                    response.Result.Success = false;
                    response.Result.Message = "Không thể lưu khách hàng.";
                }
            }
            catch (Exception ex)
            {
                Log.Error(nameof(LuuKhachHang), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }
    }
}
