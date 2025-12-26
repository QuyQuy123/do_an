# Hướng Dẫn Chạy Dự Án Trên IntelliJ IDEA

## Yêu Cầu Hệ Thống

1. **IntelliJ IDEA** (Ultimate Edition hoặc Community Edition với plugin .NET)
   - Tải tại: https://www.jetbrains.com/idea/download/
   - Hoặc sử dụng **JetBrains Rider** (IDE chuyên dụng cho .NET) - Khuyến nghị
   - Tải Rider tại: https://www.jetbrains.com/rider/

2. **.NET SDK 6.0** hoặc cao hơn
   - Kiểm tra phiên bản: `dotnet --version`
   - Tải tại: https://dotnet.microsoft.com/download/dotnet/6.0

3. **SQL Server** (để chạy database)
   - SQL Server Express hoặc SQL Server LocalDB
   - Hoặc SQL Server Developer Edition

4. **Redis** (nếu dự án sử dụng)
   - Có thể cài đặt Redis hoặc sử dụng Docker

---

## Các Bước Cài Đặt và Chạy Dự Án

### Bước 1: Cài Đặt Plugin .NET cho IntelliJ IDEA (Nếu dùng IntelliJ IDEA)

1. Mở IntelliJ IDEA
2. Vào **File** → **Settings** (hoặc **Ctrl+Alt+S**)
3. Chọn **Plugins**
4. Tìm kiếm "**.NET**" hoặc "**Rider**"
5. Cài đặt plugin **.NET** hoặc **Rider Plugin**
6. Khởi động lại IntelliJ IDEA

**Lưu ý:** Nếu bạn có JetBrains Rider, không cần cài plugin này vì Rider đã hỗ trợ .NET sẵn.

---

### Bước 2: Mở Solution trong IntelliJ IDEA/Rider

1. Mở IntelliJ IDEA hoặc JetBrains Rider
2. Chọn **File** → **Open**
3. Chọn file `UniversityManagement.sln` trong thư mục gốc của dự án
4. Đợi IntelliJ/Rider index và restore các packages NuGet

---

### Bước 3: Cấu Hình Database

1. Mở file `UniversityManagement.CMS/appsettings.json`
2. Kiểm tra connection string:
   ```json
   "ConnectionStrings": {
     "MainDBContext": "Server=.; Database=testcbh1;User Id=sa;Password=123;TrustServerCertificate=True;"
   }
   ```
3. Điều chỉnh connection string theo môi trường của bạn:
   - `Server=.` → Tên server SQL Server của bạn (hoặc `localhost`)
   - `Database=testcbh1` → Tên database bạn muốn sử dụng
   - `User Id=sa;Password=123` → Thông tin đăng nhập SQL Server của bạn

4. Tạo database (nếu chưa có):
   - Mở SQL Server Management Studio (SSMS)
   - Tạo database mới với tên trong connection string
   - Hoặc dự án sẽ tự động tạo database khi chạy lần đầu (nếu có quyền)

---

### Bước 4: Restore NuGet Packages

1. Mở **Terminal** trong IntelliJ/Rider (View → Tool Windows → Terminal)
2. Chạy lệnh:
   ```bash
   dotnet restore
   ```
3. Đợi quá trình restore hoàn tất

---

### Bước 5: Build Solution

1. Trong IntelliJ/Rider, chọn **Build** → **Build Solution**
   - Hoặc nhấn **Ctrl+Shift+B** (Windows/Linux) hoặc **Cmd+Shift+B** (Mac)
2. Kiểm tra xem có lỗi build không
3. Nếu có lỗi, kiểm tra lại:
   - .NET SDK đã cài đặt đúng chưa
   - Connection string đã đúng chưa
   - Các packages NuGet đã được restore chưa

---

### Bước 6: Chạy Dự Án

#### Cách 1: Chạy từ IntelliJ/Rider

1. Mở file `UniversityManagement.CMS/Program.cs`
2. Click chuột phải vào file → **Run 'Program'**
   - Hoặc tìm nút **Run** (▶) ở góc trên bên phải
   - Hoặc nhấn **Shift+F10**

3. Hoặc cấu hình Run Configuration:
   - Vào **Run** → **Edit Configurations...**
   - Click **+** → Chọn **.NET Project**
   - Chọn project: `UniversityManagement.CMS`
   - **Chọn Profile** (trong phần "Application arguments" hoặc "Environment variables"):
     - `UniversityManagement.CMS-Development` (cho môi trường Development)
     - `UniversityManagement.CMS-Production` (cho môi trường Production)
   - Click **OK**
   - Nhấn **Run** hoặc **Debug**

4. **Chọn Run Profile từ dropdown:**
   - Ở thanh toolbar, bạn sẽ thấy dropdown bên cạnh nút Run
   - Chọn profile phù hợp: `UniversityManagement.CMS-Development` (khuyến nghị cho lần đầu)

#### Cách 2: Chạy từ Terminal

1. Mở Terminal trong IntelliJ/Rider
2. Di chuyển đến thư mục project:
   ```bash
   cd UniversityManagement.CMS
   ```
3. Chạy lệnh:
   ```bash
   dotnet run
   ```
4. Dự án sẽ chạy và hiển thị URL (thường là `http://localhost:5000` hoặc `https://localhost:5001`)

---

### Bước 7: Kiểm Tra Kết Quả

1. Mở trình duyệt
2. Truy cập URL được hiển thị trong console:
   - **Development mode**: `https://localhost:5003` hoặc `http://localhost:5002`
   - **Production mode**: URL sẽ được hiển thị trong console
   - **IIS Express**: `http://localhost:52471` (nếu chạy với IIS Express)
3. Nếu trang web hiển thị, bạn đã chạy thành công!

**Lưu ý:** Ports có thể được cấu hình trong file `Properties/launchSettings.json`

---

## Cấu Hình Bổ Sung

### Cấu Hình Environment Variables

1. Tạo file `appsettings.Development.json` trong thư mục `UniversityManagement.CMS` (nếu chưa có)
2. Copy nội dung từ `appsettings.json` và điều chỉnh các giá trị cho môi trường development

### Cấu Hình Redis (Nếu cần)

1. Kiểm tra cấu hình Redis trong `appsettings.json`
2. Đảm bảo Redis server đang chạy
3. Hoặc comment/disable Redis nếu không sử dụng

### Cấu Hình Email (Nếu cần)

1. Kiểm tra cấu hình email trong `appsettings.json`
2. Điều chỉnh thông tin SMTP nếu cần

---

## Xử Lý Lỗi Thường Gặp

### Lỗi: "Cannot find .NET SDK"

**Giải pháp:**
- Kiểm tra .NET SDK đã cài đặt: `dotnet --version`
- Cài đặt .NET SDK 6.0 từ https://dotnet.microsoft.com/download
- Khởi động lại IntelliJ/Rider

### Lỗi: "Connection to database failed"

**Giải pháp:**
- Kiểm tra SQL Server đang chạy
- Kiểm tra connection string trong `appsettings.json`
- Đảm bảo database đã được tạo
- Kiểm tra quyền truy cập SQL Server

### Lỗi: "Package restore failed"

**Giải pháp:**
- Chạy `dotnet restore` trong terminal
- Kiểm tra kết nối internet
- Xóa thư mục `bin` và `obj`, sau đó restore lại

### Lỗi: "Port already in use"

**Giải pháp:**
- Thay đổi port trong `appsettings.json` hoặc `launchSettings.json`
- Hoặc dừng ứng dụng đang chạy trên port đó

---

## Cấu Trúc Dự Án

- **UniversityManagement.CMS**: Project chính (Web Application)
- **UniversityManagement.Core**: Core logic và extensions
- **UniversityManagement.Data**: Data access layer (DbContext, Repositories)
- **UniversityManagement.Services**: Business services
- **UniversityManagement.Common**: Common utilities và constants
- **UniversityManagement.Models**: Data models
- **UniversityManagement.Business**: Business logic layer
- **UniversityManagement.Infrastructure**: Infrastructure services

---

## Lưu Ý

1. **Lần đầu chạy**: Dự án có thể tự động chạy migrations để tạo database schema
2. **Hot Reload**: IntelliJ/Rider hỗ trợ hot reload khi code thay đổi
3. **Debugging**: Sử dụng breakpoints để debug như các dự án .NET khác
4. **NuGet Packages**: Tất cả packages được quản lý qua `.csproj` files

---

## Tài Liệu Tham Khảo

- [.NET Documentation](https://docs.microsoft.com/dotnet/)
- [JetBrains Rider Documentation](https://www.jetbrains.com/help/rider/)
- [IntelliJ IDEA .NET Support](https://www.jetbrains.com/help/idea/dotnet.html)

---

**Chúc bạn thành công!** 🚀

