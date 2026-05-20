#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
// ===================================================================================
// Táº¥t cáº£ cÃ¡c quyá»n Ä‘Æ°á»£c báº£o lÆ°u. Cáº¥m sao chÃ©p toÃ n bá»™ hoáº·c má»™t pháº§n báº±ng phÆ°Æ¡ng tiá»‡n
// Ä‘iá»‡n tá»­, cÆ¡ khÃ­ hoáº·c báº¥t ká»³ hÃ¬nh thá»©c sao chÃ©p nÃ o khÃ¡c mÃ  chÆ°a cÃ³ sá»± cháº¥p nháº­n
// cá»§a chá»§ sá»Ÿ há»¯u quyá»n tÃ¡c giáº£.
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
    /// Provider xá»­ lÃ½ nghiá»‡p vá»¥ liÃªn quan Ä‘áº¿n khÃ¡ch hÃ ng (Customer).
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
        /// Táº¡o má»™t record thÃ´ng tin khÃ¡ch hÃ ng má»›i.
        /// </summary>
        /// <param name="fullName">Há» vÃ  tÃªn khÃ¡ch hÃ ng</param>
        /// <param name="phoneNumber">Sá»‘ Ä‘iá»‡n thoáº¡i</param>
        /// <param name="email">Email</param>
        /// <param name="idcard">Sá»‘ CMND/CCCD</param>
        /// <param name="address">Äá»‹a chá»‰</param>
        /// <returns>Business object Customer vá»«a Ä‘Æ°á»£c táº¡o, hoáº·c null náº¿u tháº¥t báº¡i</returns>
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
        /// Láº¥y danh sÃ¡ch khÃ¡ch hÃ ng, cÃ³ há»— trá»£ phÃ¢n trang.
        /// </summary>
        /// <param name="readOnly">Náº¿u true, dÃ¹ng transaction ReadUncommitted Ä‘á»ƒ tá»‘i Æ°u hiá»‡u suáº¥t</param>
        /// <param name="searchText">Tá»« khoÃ¡ tÃ¬m kiáº¿m (tÃªn hoáº·c sá»‘ Ä‘iá»‡n thoáº¡i). Äá»ƒ trá»‘ng Ä‘á»ƒ láº¥y táº¥t cáº£</param>
        /// <param name="pageIndex">Sá»‘ trang hiá»‡n táº¡i (báº¯t Ä‘áº§u tá»« 1)</param>
        /// <param name="pageSize">Sá»‘ báº£n ghi má»—i trang</param>
        /// <param name="totalRecord">Tá»•ng sá»‘ báº£n ghi (out parameter)</param>
        /// <returns>CustomerCollection chá»©a danh sÃ¡ch khÃ¡ch hÃ ng theo trang</returns>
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

            // Äáº¿m tá»•ng sá»‘ báº£n ghi
            var countCollection = new CustomerCollection();
            totalRecord = countCollection.GetDbCount(filters);

            // Hiá»‡u chá»‰nh pageIndex
            pageIndex = CorrectPageIndex(totalRecord, pageIndex, pageSize);

            // Láº¥y dá»¯ liá»‡u theo trang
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
