# Vinahelp.Common.Shared

## Mục đích

`Vinahelp.Common.Shared` là thư viện **dùng chung toàn hệ thống**, chứa các **contracts, enums, records và request/response types** được chia sẻ giữa tầng **Server** và tầng **Client (Blazor WASM)**.

Project này đóng vai trò là **biên giới giao tiếp (communication boundary)** giữa hai đầu của ứng dụng: mọi kiểu dữ liệu truyền qua HTTP đều phải được định nghĩa tại đây.

> **Quy tắc vàng**: Không được đặt bất kỳ logic nghiệp vụ, truy vấn database, hay dependency vào `Vinahelp.Common` tại project này. Chỉ chứa các **kiểu dữ liệu thuần túy (POCO/DTO/Record)** và **enum**.

---

## Vị trí trong kiến trúc Solution

```
Solution/
├── Vinahelp.Common.Shared/     ← Project này — Contracts dùng chung toàn hệ thống
├── Vinahelp.Common/            ← Server-side utilities (Caches, Extensions, Configuration)
├── Vinahelp.Common.Blazor.Client/  ← Client-side utilities (Services, Components)
└── Vinahelp.NongNghiep.Qlsx/
    ├── Shared/                 ← Contracts dùng chung cho module Qlsx (Server ↔ Client)
    ├── Server/                 ← API Controllers, Commands
    └── Client/                 ← Blazor WebAssembly pages
```

**Dependency flow:**
- `Vinahelp.NongNghiep.Qlsx.Shared` → **tham chiếu** `Vinahelp.Common.Shared`
- `Vinahelp.NongNghiep.Qlsx.Server` → **tham chiếu** `Vinahelp.Common.Shared`
- `Vinahelp.NongNghiep.Qlsx.Client` → **tham chiếu** `Vinahelp.Common.Shared`

---

## Cấu trúc thư mục

```
Vinahelp.Common.Shared/
├── Readme.md                          ← File này
├── Vinahelp.Common.Shared.csproj      ← Target: netstandard2.0, Dep: Newtonsoft.Json
├── Enums.cs                           ← Toàn bộ enum dùng chung hệ thống
└── Contracts/
    ├── WindowDimension.cs             ← DTO kích thước cửa sổ trình duyệt
    ├── Records/
    │   ├── UserRemoteRecord.cs        ← Thông tin user trả về từ remote service
    │   └── DepartmentRemoteRecord.cs  ← Thông tin phòng ban từ remote service
    ├── Requests/
    │   └── TrackUserInfoRequest.cs    ← Request gửi lên server để tracking user
    └── Responses/
        ├── ResultResponse.cs          ← Kết quả xử lý (Success, Message, ErrorCode)
        ├── ListResponse<T>.cs         ← Response danh sách có phân trang
        ├── ObjectResponse<T>.cs       ← Response trả về 1 object
        └── BoolResponse.cs            ← Response trả về giá trị bool
```

---

## Chi tiết các thành phần

### `Enums.cs` — Enum toàn hệ thống

| Enum | Mô tả |
|------|-------|
| `DeviceType` | Loại thiết bị: `Desktop = 1`, `Mobile = 2` |
| `MessageType` | Loại thông báo: `Error = 1`, `Warning = 2`, `Success = 3` |
| `ErrorCodeType` | Mã lỗi chuẩn HTTP + custom: `Exception`, `DangNhapThatBai`, `Unauthorized`... |
| `UploadStatus` | Trạng thái upload file: `Waiting`, `Uploading`, `UploadingFailed`, `Done` |

---

### `Contracts/Responses/` — Kiểu Response chuẩn (BẮT BUỘC dùng)

> ⚠️ **Mọi API endpoint đều phải trả về một trong các kiểu dưới đây. Không được trả về kiểu tùy tiện.**

#### `ResultResponse` — Kết quả xử lý cơ bản

```csharp
public class ResultResponse
{
    public bool Success { get; set; }       // Mặc định: true
    public string Message { get; set; }     // Thông báo lỗi (nullable)
    public int ErrorCode { get; set; }      // Mã lỗi (0 = không có lỗi)
}
```

#### `ListResponse<T>` — Danh sách có phân trang

```csharp
public class ListResponse<T> where T : class
{
    public ResultResponse Result { get; set; }
    public int? PageIndex { get; set; }
    public int? PageSize { get; set; }
    public int? TotalRecord { get; set; }
    public decimal? TotalMoney { get; set; }
    public int? TotalPage { get; }          // Tự tính từ PageSize và TotalRecord
    public List<T> Data { get; set; }
}
```

**Dùng khi:** API trả về danh sách (GetList, Search, paging).

#### `ObjectResponse<T>` — Một đối tượng

```csharp
public class ObjectResponse<T> where T : class
{
    public ResultResponse Result { get; set; }
    public T Object { get; set; }
}
```

**Dùng khi:** API trả về 1 đối tượng duy nhất (GetById, GetDetail).

#### `BoolResponse` — Kết quả boolean

```csharp
public class BoolResponse
{
    public ResultResponse Result { get; set; }
    public bool Value { get; set; }
}
```

**Dùng khi:** API kiểm tra điều kiện (CheckExists, IsValid...).

---

### `Contracts/Records/` — Remote Records

Remote Records là các DTO dùng để nhận dữ liệu từ **external/remote service** (ví dụ: SSO, Identity Service). Chúng **không map trực tiếp** với entity database của project này.

| Class | Mô tả |
|-------|-------|
| `UserRemoteRecord` | Thông tin người dùng: `UserIdentifier`, `FullName`, `Email`, `Token`, `Department` |
| `DepartmentRemoteRecord` | Thông tin phòng ban: `DepartmentIdentifier`, `DepartmentName`, `Email` |

---

### `Contracts/Requests/` — Request DTOs

| Class | Mô tả |
|-------|-------|
| `TrackUserInfoRequest` | Gửi lên server để ghi log hoạt động người dùng: `UserId`, `IpAddress`, `DeviceName`, `Agent`, `PageUrl` |

---

### `Contracts/WindowDimension.cs`

DTO truyền kích thước cửa sổ trình duyệt từ Client (JavaScript interop) lên Server hoặc lưu trong session.

```csharp
public class WindowDimension
{
    public int Width { get; set; }
    public int Height { get; set; }
}
```

---

## Quy tắc thêm code vào project này

### ✅ Được phép thêm:
- **Enum** mang tính hệ thống, dùng ở cả Server lẫn Client
- **Response type** mới nếu chưa có kiểu phù hợp (nhưng phải thảo luận với team)
- **Record** (DTO) nhận dữ liệu từ remote service
- **Request DTO** dùng để gọi API từ Client lên Server

### ❌ Không được phép:
- Thêm logic nghiệp vụ (business logic)
- Tham chiếu đến project `Vinahelp.NongNghiep.*` hoặc `Vinahelp.Common`
- Thêm dependency nặng (EF Core, LLBLGen, HttpClient...)
- Định nghĩa DTO riêng của từng module tại đây (phải đặt trong `TenModule.Shared`)

---

## Target Framework & Dependencies

| Thuộc tính | Giá trị |
|-----------|---------|
| Target Framework | `netstandard2.0` (tương thích cả Server .NET 8 lẫn Client WASM) |
| Dependency | `Newtonsoft.Json 13.0.3` |

> `netstandard2.0` được chọn để đảm bảo project này có thể được tham chiếu từ cả ASP.NET Core Server lẫn Blazor WebAssembly Client mà không bị lỗi compatibility.
