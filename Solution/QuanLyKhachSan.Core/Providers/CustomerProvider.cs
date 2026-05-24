#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
// ===================================================================================
// Tất cả các quyền được bảo lưu. Cấm sao chép toàn bộ hoặc một phần bằng phương tiện
// điện tử, cơ khí hoặc bất kỳ hình thức sao chép nào khác mà chưa có sự chấp nhận
// của chủ sở hữu quyền tác giả.
//
#endregion

using SD.LLBLGen.Pro.ORMSupportClasses;
using System.Data;
using QuanLyKhachSan.Core.Business;
using QuanLyKhachSan.Core.Data.CollectionClasses;
using QuanLyKhachSan.Core.Data.EntityClasses;
using QuanLyKhachSan.Core.Data.HelperClasses;

namespace QuanLyKhachSan.Core.Providers
{
    /// <summary>
    /// Provider xử lý nghiệp vụ liên quan đến khách hàng (Customer).
    /// </summary>
    public class CustomerProvider : ProviderBase
    {
        #region Constructor

        public CustomerProvider(ProviderFactory providers)
            : base(providers)
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// Tạo một record thông tin khách hàng mới.
        /// </summary>
        /// <param name="fullName">Họ và tên khách hàng</param>
        /// <param name="phoneNumber">Số điện thoại</param>
        /// <param name="email">Email</param>
        /// <param name="idcard">Số CMND/CCCD</param>
        /// <param name="address">Địa chỉ</param>
        /// <returns>Business object Customer vừa được tạo, hoặc null nếu thất bại</returns>
        public Customer CreateCustomer(string fullName, string phoneNumber, string email, string idcard, string address)
        {
            var entity = new CustomerEntity
            {
                FullName    = fullName,
                PhoneNumber = phoneNumber,
                Email       = email,
                Idcard      = idcard,
                Address     = address
            };

            if (entity.Save())
            {
                return new Customer(Providers, entity);
            }

            return null;
        }

        /// <summary>
        /// Lấy danh sách khách hàng, có hỗ trợ phân trang.
        /// </summary>
        /// <param name="readOnly">Nếu true, dùng transaction ReadUncommitted để tối ưu hiệu suất</param>
        /// <param name="searchText">Từ khoá tìm kiếm (tên hoặc số điện thoại). Để trống để lấy tất cả</param>
        /// <param name="pageIndex">Số trang hiện tại (bắt đầu từ 1)</param>
        /// <param name="pageSize">Số bản ghi mỗi trang</param>
        /// <param name="totalRecord">Tổng số bản ghi (out parameter)</param>
        /// <returns>CustomerCollection chứa danh sách khách hàng theo trang</returns>
        public CustomerCollection Search(bool readOnly, string searchText, int pageIndex, int pageSize, out int totalRecord)
        {
            // Filters
            var filters = new PredicateExpression();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var textFilter = new PredicateExpression();
                textFilter.Add(CustomerFields.FullName % ($"%{searchText}%"));
                textFilter.AddWithOr(CustomerFields.PhoneNumber % ($"%{searchText}%"));
                filters.Add(textFilter);
            }

            // Sorter
            var sorter = new SortExpression();
            sorter.Add(CustomerFields.FullName | SortOperator.Ascending);

            // Đếm tổng số bản ghi
            var countCollection = new CustomerCollection();
            totalRecord = countCollection.GetDbCount(filters);

            // Hiệu chỉnh pageIndex
            pageIndex = CorrectPageIndex(totalRecord, pageIndex, pageSize);

            // Lấy dữ liệu theo trang
            var collection = new CustomerCollection();
            if (readOnly)
            {
                using (var tran = new Transaction(IsolationLevel.ReadUncommitted, TransactionName))
                {
                    collection.Transaction = tran;
                    collection.GetMulti(filters, pageSize, sorter, null, 0, pageSize * (pageIndex - 1));
                    collection.Transaction = null;
                }
            }
            else
            {
                collection.GetMulti(filters, pageSize, sorter, null, 0, pageSize * (pageIndex - 1));
            }

            return collection;
        }

        #endregion

        #region Lookup

        /// <summary>Lấy Customer theo ID. Trả về null nếu không tìm thấy.</summary>
        public Customer GetById(long customerId)
        {
            var entity = new CustomerEntity();
            bool found = entity.FetchUsingPK(customerId);
            return found ? new Customer(Providers, entity) : null;
        }

        #endregion
    }
}
