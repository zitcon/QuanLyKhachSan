using Microsoft.AspNetCore.Components;
using QuanLyKhachSan.Client.Contracts;
using QuanLyKhachSan.Client.Core.Providers;
using QuanLyKhachSan.Client.Pages.KhachHang.Components;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Customer;

namespace QuanLyKhachSan.Client.Pages.KhachHang
{
    public partial class KhachHang
    {
        #region Inject

        [Inject] private CustomerClientProvider CustomerProvider { get; set; } = null!;

        #endregion


        #region Properties

        private ModalEditKhachHang _modalEdit = null!;

        private string _searchText = string.Empty;
        private bool   _isLoading  = false;
        private string _errorMsg   = string.Empty;

        private List<CustomerRecord> _danhSach    = new();
        private int                  _totalRecord = 0;
        private int                  _pageIndex   = 1;
        private int                  _pageSize    = 20;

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
            _pageIndex = 1;
            await LoadData();
        }

        private async Task LamMoi()
        {
            _searchText = string.Empty;
            _pageIndex  = 1;
            await LoadData();
        }

        private Task MoModalThem()
        {
            return _modalEdit.ShowAddModal();
        }

        private Task MoModalSua(CustomerRecord kh)
        {
            return _modalEdit.ShowEditModal(kh);
        }

        private async Task XoaKhachHang(CustomerRecord kh)
        {
            var result = await CustomerProvider.DeleteAsync(kh.CustomerId);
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
            if (arg.KhachHang == null) return;

            var request = new SaveCustomerRequest
            {
                CustomerId  = arg.KhachHang.CustomerId,
                FullName    = arg.KhachHang.FullName,
                PhoneNumber = arg.KhachHang.PhoneNumber,
                Email       = arg.KhachHang.Email,
                Idcard      = arg.KhachHang.Idcard,
                Address     = arg.KhachHang.Address,
            };

            var response = await CustomerProvider.SaveAsync(request);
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

        private async Task ChangePage(int newPage)
        {
            _pageIndex = newPage;
            await LoadData();
        }

        #endregion


        #region Helper Methods

        private async Task LoadData()
        {
            _isLoading = true;
            _errorMsg  = string.Empty;
            StateHasChanged();

            var response = await CustomerProvider.SearchAsync(_searchText, _pageIndex, _pageSize);
            if (response != null && response.Result.Success)
            {
                _danhSach    = response.Data;
                _totalRecord = response.TotalRecord;
            }
            else
            {
                _errorMsg = response?.Result.Message ?? "Không thể tải dữ liệu khách hàng.";
                _danhSach = new List<CustomerRecord>();
            }

            _isLoading = false;
            StateHasChanged();
        }

        #endregion
    }
}
