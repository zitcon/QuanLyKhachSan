using Microsoft.AspNetCore.Components;
using QuanLyKhachSan.Client.Contracts;
using QuanLyKhachSan.Client.Core.Providers;
using QuanLyKhachSan.Client.Pages.Phong.Components;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Room;

namespace QuanLyKhachSan.Client.Pages.Phong
{
    public partial class Phong
    {
        #region Inject

        [Inject] private RoomClientProvider RoomProvider { get; set; } = null!;

        #endregion


        #region Properties

        private ModalEditPhong _modalEdit = null!;

        private string _searchTen  = string.Empty;
        private bool   _isLoading  = false;
        private string _errorMsg   = string.Empty;

        private List<RoomRecord> _danhSach = new();

        #endregion


        #region Override Methods

        protected override async Task OnInitializedAsync()
        {
            await LoadData();
        }

        #endregion


        #region Event Methods

        private async Task TimKiem()
        {
            await LoadData();
        }

        private async Task LamMoi()
        {
            _searchTen = string.Empty;
            await LoadData();
        }

        private Task MoModalThem()
        {
            return _modalEdit.ShowAddModal();
        }

        private Task MoModalSua(RoomRecord p)
        {
            return _modalEdit.ShowEditModal(p);
        }

        private async Task XoaPhong(RoomRecord p)
        {
            var result = await RoomProvider.DeleteAsync(p.RoomId);
            if (result != null && result.Success)
            {
                await LoadData();
            }
            else
            {
                _errorMsg = result?.Message ?? "Xóa thất bại.";
                StateHasChanged();
            }
        }

        private async Task OnModalSubmit(CallBackArgument arg)
        {
            if (arg.Phong == null) return;

            var request = new SaveRoomRequest
            {
                RoomId   = arg.Phong.RoomId,
                Name     = arg.Phong.Name,
                Price    = arg.Phong.Price,
                Capacity = arg.Phong.Capacity,
            };

            var response = await RoomProvider.SaveAsync(request);
            if (response != null && response.Result.Success)
            {
                _errorMsg = string.Empty;
                await LoadData();
            }
            else
            {
                _errorMsg = response?.Result.Message ?? "Lưu thất bại.";
                StateHasChanged();
            }
        }

        #endregion


        #region Helper Methods

        private async Task LoadData()
        {
            _isLoading = true;
            _errorMsg  = string.Empty;
            StateHasChanged();

            var response = await RoomProvider.ListAsync();
            if (response != null && response.Result.Success)
            {
                var all = response.Data;
                // Filter client-side nếu có searchTen
                _danhSach = string.IsNullOrWhiteSpace(_searchTen)
                    ? all
                    : all.Where(r => r.Name.Contains(_searchTen, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            else
            {
                _errorMsg = response?.Result.Message ?? "Không thể tải dữ liệu phòng.";
                _danhSach = new List<RoomRecord>();
            }

            _isLoading = false;
            StateHasChanged();
        }

        #endregion
    }
}
