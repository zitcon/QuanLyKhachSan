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

using System.ComponentModel;
using QuanLyKhachSan.Core.Data.EntityClasses;
using Vinahelp.Common;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Core.Business
{
    /// <summary>
    /// Abstract base class for all business objects.
    /// Wraps an LLBLGen entity and delegates persistence operations to it.
    /// </summary>
    /// <typeparam name="E">The LLBLGen entity type (must inherit CommonEntityBase)</typeparam>
    public abstract class BusinessEntity<E> : BusinessBase
        where E : CommonEntityBase
    {
        private readonly E _backingEntity;

        public E BackingEntity => _backingEntity;

        protected BusinessEntity(E backingEntity) : base()
        {
            _backingEntity = backingEntity ?? throw new ArgumentNullException(nameof(backingEntity));
        }

        public virtual new bool Save() => _backingEntity.Save();
        public override bool IsDirty => _backingEntity.IsDirty;
        public override bool IsNew   => _backingEntity.IsNew;
        public override string Error => ((IDataErrorInfo)BackingEntity).Error;
    }
}
