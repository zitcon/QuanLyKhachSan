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
    /// Provider xử lý nghiệp vụ liên quan đến phòng (Room).
    /// </summary>
    public class RoomProvider : ProviderBase
    {
        #region Constructor

        public RoomProvider(ProviderFactory providers)
            : base(providers)
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// Tạo một record thông tin phòng mới.
        /// </summary>
        /// <param name="name">Tên phòng</param>
        /// <param name="capacity">Sức chứa tối đa</param>
        /// <param name="price">Giá phòng</param>
        /// <returns>Business object Room vừa được tạo, hoặc null nếu thất bại</returns>
        public Room CreateRoom(string name, int capacity, decimal price)
        {
            var entity = new RoomEntity
            {
                Name     = name,
                Capacity = capacity,
                Price    = price
            };

            if (entity.Save())
            {
                return new Room(Providers, entity);
            }

            return null;
        }

        /// <summary>
        /// Lấy danh sách tất cả các phòng (không phân trang).
        /// </summary>
        /// <param name="readOnly">Nếu true, dùng transaction ReadUncommitted để tối ưu hiệu suất</param>
        /// <returns>RoomCollection chứa toàn bộ danh sách phòng</returns>
        public RoomCollection ListRooms(bool readOnly)
        {
            // Filters — lấy tất cả phòng
            var filters = new PredicateExpression();

            // Sorter
            var sorter = new SortExpression();
            sorter.Add(RoomFields.Name | SortOperator.Ascending);

            var collection = new RoomCollection();
            if (readOnly)
            {
                using (var tran = new Transaction(IsolationLevel.ReadUncommitted, TransactionName))
                {
                    collection.Transaction = tran;
                    collection.GetMulti(filters, 0, sorter);
                    collection.Transaction = null;
                }
            }
            else
            {
                collection.GetMulti(filters, 0, sorter);
            }

            return collection;
        }

        #endregion

        #region Lookup

        /// <summary>Lấy Room theo ID. Trả về null nếu không tìm thấy.</summary>
        public Room GetById(int roomId)
        {
            var entity = new RoomEntity();
            bool found = entity.FetchUsingPK(roomId);
            return found ? new Room(Providers, entity) : null;
        }

        #endregion
    }
}
