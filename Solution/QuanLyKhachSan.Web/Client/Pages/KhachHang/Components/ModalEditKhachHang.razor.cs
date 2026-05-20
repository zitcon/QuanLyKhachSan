using Microsoft.AspNetCore.Components;
using QuanLyKhachSan.Client.Contracts;
using QuanLyKhachSan.Shared.Contracts.Records;

namespace QuanLyKhachSan.Client.Pages.KhachHang.Components
{
    public partial class ModalEditKhachHang
    {
        #region Properties

        [Parameter]
        public EventCallback<CallBackArgument> OnUpdateSubmit { get; set; }

        private string  _mode         = "Add";
        private List<string> _errorMessages = new();
        private string  _showModal    = "none";
        private bool    _isProcessing = false;
        private CustomerRecord? _record = null;

        #endregion


        #region Event Methods

        public Task ShowAddModal()
        {
            _errorMessages.Clear();
            _mode      = "Add";
            _record    = new CustomerRecord();
            _showModal = "block";
            StateHasChanged();
            return Task.CompletedTask;
        }

        public Task ShowEditModal(CustomerRecord record)
        {
            _errorMessages.Clear();
            _mode   = "Edit";
            _record = new CustomerRecord
            {
                CustomerId  = record.CustomerId,
                FullName    = record.FullName,
                PhoneNumber = record.PhoneNumber,
                Email       = record.Email,
                Idcard      = record.Idcard,
                Address     = record.Address,
            };
            _showModal = "block";
            StateHasChanged();
            return Task.CompletedTask;
        }

        public Task HideModal()
        {
            _errorMessages.Clear();
            _showModal = "none";
            _record    = null;
            StateHasChanged();
            return Task.CompletedTask;
        }

        private async Task SubmitSave()
        {
            _isProcessing = true;
            _errorMessages.Clear();

            // Validate
            if (string.IsNullOrWhiteSpace(_record!.FullName))
                _errorMessages.Add("Họ và tên không được để trống.");

            if (string.IsNullOrWhiteSpace(_record.PhoneNumber))
                _errorMessages.Add("Số điện thoại không được để trống.");

            if (_errorMessages.Any())
            {
                _isProcessing = false;
                StateHasChanged();
                return;
            }

            // Callback về trang cha — trang cha sẽ gọi API Save
            var arg = new CallBackArgument { KhachHang = _record };
            await OnUpdateSubmit.InvokeAsync(arg);
            await HideModal();

            _isProcessing = false;
        }

        #endregion
    }
}
