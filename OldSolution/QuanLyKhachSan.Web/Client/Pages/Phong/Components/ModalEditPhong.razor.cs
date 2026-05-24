using Microsoft.AspNetCore.Components;
using QuanLyKhachSan.Client.Contracts;
using QuanLyKhachSan.Shared.Contracts.Records;

namespace QuanLyKhachSan.Client.Pages.Phong.Components
{
    public partial class ModalEditPhong
    {
        #region Properties

        [Parameter]
        public EventCallback<CallBackArgument> OnUpdateSubmit { get; set; }

        private string       _mode         = "Add";
        private List<string> _errorMessages = new();
        private string       _showModal    = "none";
        private bool         _isProcessing = false;
        private RoomRecord?  _record       = null;

        #endregion


        #region Event Methods

        public Task ShowAddModal()
        {
            _errorMessages.Clear();
            _mode      = "Add";
            _record    = new RoomRecord();
            _showModal = "block";
            StateHasChanged();
            return Task.CompletedTask;
        }

        public Task ShowEditModal(RoomRecord record)
        {
            _errorMessages.Clear();
            _mode   = "Edit";
            _record = new RoomRecord
            {
                RoomId   = record.RoomId,
                Name     = record.Name,
                Price    = record.Price,
                Capacity = record.Capacity,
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
            if (string.IsNullOrWhiteSpace(_record!.Name))
                _errorMessages.Add("Tên phòng không được để trống.");

            if (_record.Capacity <= 0)
                _errorMessages.Add("Sức chứa phải lớn hơn 0.");

            if (_record.Price <= 0)
                _errorMessages.Add("Giá phòng phải lớn hơn 0.");

            if (_errorMessages.Any())
            {
                _isProcessing = false;
                StateHasChanged();
                return;
            }

            var arg = new CallBackArgument { Phong = _record };
            await OnUpdateSubmit.InvokeAsync(arg);
            await HideModal();

            _isProcessing = false;
        }

        #endregion
    }
}
