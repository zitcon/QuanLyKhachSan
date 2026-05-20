using Microsoft.AspNetCore.Components;
using QuanLyKhachSan.Client.Core.Providers;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Booking;

namespace QuanLyKhachSan.Client.Pages.DatPhong
{
    public partial class DatPhong
    {
        #region Inject

        [Inject] private BookingClientProvider BookingProvider { get; set; } = null!;
        [Inject] private RoomClientProvider    RoomProvider    { get; set; } = null!;

        #endregion


        #region Properties

        private bool   _isLoading = false;
        private string _errorMsg  = string.Empty;

        private string    _searchKhach    = string.Empty;
        private string    _searchPhong    = string.Empty;
        private DateTime? _searchNgayNhan = null;

        private List<BookingRecord> _danhSach    = new();
        private List<BookingRecord> _allData     = new();
        private List<RoomRecord>    _danhSachPhong = new();

        // Form đặt phòng mới
        private bool        _showFormDat  = false;
        private BookRoomRequest _formDat  = new BookRoomRequest { CheckInDate = DateTime.Today, CheckOutDate = DateTime.Today.AddDays(1) };
        private string       _formDatError = string.Empty;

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
            ApplyFilter();
            await Task.CompletedTask;
        }

        private async Task LamMoi()
        {
            _searchKhach    = string.Empty;
            _searchPhong    = string.Empty;
            _searchNgayNhan = null;
            await LoadData();
        }

        private void MoFormDat()
        {
            _formDat = new BookRoomRequest { CheckInDate = DateTime.Today, CheckOutDate = DateTime.Today.AddDays(1) };
            _formDatError = string.Empty;
            _showFormDat  = true;
            StateHasChanged();
        }

        private void DongFormDat()
        {
            _showFormDat = false;
            StateHasChanged();
        }

        private async Task SubmitDatPhong()
        {
            _formDatError = string.Empty;

            if (_formDat.CustomerId <= 0) { _formDatError = "Vui lòng nhập ID khách hàng."; return; }
            if (_formDat.RoomId    <= 0) { _formDatError = "Vui lòng chọn phòng."; return; }
            if (_formDat.CheckOutDate <= _formDat.CheckInDate) { _formDatError = "Ngày trả phòng phải sau ngày nhận phòng."; return; }

            var response = await BookingProvider.BookRoomAsync(_formDat);
            if (response != null && response.Result.Success)
            {
                _showFormDat = false;
                await LoadData();
            }
            else
            {
                _formDatError = response?.Result.Message ?? "Đặt phòng thất bại.";
                StateHasChanged();
            }
        }

        private async Task GopPhong(BookingRecord booking)
        {
            // Demo: gộp vào phòng đầu tiên trong danh sách
            var phongDich = _danhSachPhong.FirstOrDefault(p => p.RoomId != booking.RoomId);
            if (phongDich == null) { _errorMsg = "Không tìm thấy phòng đích để gộp."; StateHasChanged(); return; }

            var request = new MergeRoomRequest { SourceRoomId = booking.RoomId, TargetRoomId = phongDich.RoomId };
            var result  = await BookingProvider.MergeRoomAsync(request);
            if (result != null && result.Success)
                await LoadData();
            else
            { _errorMsg = result?.Message ?? "Gộp phòng thất bại."; StateHasChanged(); }
        }

        private async Task TachPhong(BookingRecord booking)
        {
            var phongMoi = _danhSachPhong.FirstOrDefault(p => p.RoomId != booking.RoomId);
            if (phongMoi == null) { _errorMsg = "Không tìm thấy phòng mới để tách."; StateHasChanged(); return; }

            var request = new SplitRoomRequest { BookingId = booking.BookingId, NewRoomId = phongMoi.RoomId };
            var result  = await BookingProvider.SplitRoomAsync(request);
            if (result != null && result.Result.Success)
                await LoadData();
            else
            { _errorMsg = result?.Result.Message ?? "Tách phòng thất bại."; StateHasChanged(); }
        }

        #endregion


        #region Helper Methods

        private async Task LoadData()
        {
            _isLoading = true;
            _errorMsg  = string.Empty;
            StateHasChanged();

            // Load song song: bookings + rooms
            var taskBookings = BookingProvider.ListAsync();
            var taskRooms    = RoomProvider.ListAsync();
            await Task.WhenAll(taskBookings, taskRooms);

            var bookingsResponse = await taskBookings;
            if (bookingsResponse != null && bookingsResponse.Result.Success)
            {
                _allData  = bookingsResponse.Data;
                _danhSach = _allData.ToList();
            }
            else
            {
                _errorMsg = bookingsResponse?.Result.Message ?? "Không tải được danh sách đặt phòng.";
                _allData  = new List<BookingRecord>();
                _danhSach = new List<BookingRecord>();
            }

            var roomsResponse = await taskRooms;
            _danhSachPhong = roomsResponse?.Data ?? new List<RoomRecord>();

            ApplyFilter();

            _isLoading = false;
            StateHasChanged();
        }

        private void ApplyFilter()
        {
            _danhSach = _allData
                .Where(dp =>
                    (string.IsNullOrWhiteSpace(_searchKhach) || dp.CustomerName.Contains(_searchKhach, StringComparison.OrdinalIgnoreCase)) &&
                    (string.IsNullOrWhiteSpace(_searchPhong) || dp.RoomName.Contains(_searchPhong, StringComparison.OrdinalIgnoreCase)) &&
                    (!_searchNgayNhan.HasValue || dp.CheckInDate.Date == _searchNgayNhan.Value.Date))
                .ToList();
            StateHasChanged();
        }

        #endregion
    }
}
