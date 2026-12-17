# ASPNET-DK24TTK8-NguyenThiNhatMinh-WebsiteBanGiay
# Sneakers

Sneakers là đồ án xây dựng website bán giày bằng ASP.NET Core MVC. Khách có thể tìm giày, chọn kích cỡ và theo dõi đơn đã đặt. Cửa hàng có khu quản trị riêng để cập nhật sản phẩm, theo dõi tồn kho và xử lý đơn hàng.

## Thông tin sinh viên thực hiện

| Thông tin | Nội dung |
| --- | --- |
| Tên | Nguyễn Thị Nhật Minh |
| Lớp | DK24TTK8 |
| Mã sinh viên | 170124921 |
| Email | minhntn100989@tvu-onschool.edu.vn |

## Chức năng

| Người dùng | Thao tác trên hệ thống |
| --- | --- |
| Khách vãng lai | Duyệt danh sách giày theo trang, tìm theo tên, lọc theo danh mục và khoảng giá, sắp xếp, xem chi tiết và thêm vào giỏ |
| Khách hàng | Đăng ký, đăng nhập, cập nhật hồ sơ và đổi mật khẩu. Khi đã đăng nhập, khách có thể đặt hàng, xem lịch sử và hủy đơn của mình khi đơn còn chờ xác nhận |
| Quản trị viên | Quản lý danh mục, sản phẩm, hình ảnh, tồn kho theo cỡ, đơn hàng và tài khoản khách hàng. Trang tổng quan hiển thị số đơn theo trạng thái, doanh thu và năm sản phẩm bán chạy |

Khách có thể thanh toán khi nhận hàng hoặc chọn chuyển khoản. Với chuyển khoản, cửa hàng tự xác nhận khoản tiền nhận được.

Đơn mới ở trạng thái **Chờ xác nhận**. Quản trị viên có thể chuyển đơn sang **Đang giao**, rồi **Hoàn thành**, hoặc hủy đơn khi còn **Chờ xác nhận** hoặc **Đang giao**. **Hoàn thành** và **Đã hủy** là hai trạng thái kết thúc.

Ứng dụng kiểm tra lại giá và số lượng của từng cỡ lúc xác nhận đặt hàng. Đơn hàng và số lượng trừ kho được ghi trong cùng một giao dịch. Khi hủy đơn hợp lệ, số lượng được trả về đúng cỡ. Trang tổng quan chỉ cộng doanh thu từ đơn hoàn thành và dùng ngày đặt hàng theo giờ Việt Nam để xác định tháng thống kê.

Khi quản trị viên chọn xóa danh mục đang có sản phẩm hoặc sản phẩm đã xuất hiện trong đơn hàng, hệ thống ẩn mục tương ứng để giữ dữ liệu liên quan. Thông báo kết quả tự đóng sau 3 giây, còn lỗi biểu mẫu được hiển thị ngay cạnh ô cần sửa.

## Công nghệ và cấu trúc

- **Ứng dụng web** dùng C#, .NET 10 và ASP.NET Core MVC. Giao diện được dựng bằng Razor Views, Bootstrap 5 và jQuery.
- **Dữ liệu** được lưu trên SQL Server và truy cập qua Entity Framework Core 10. Cơ sở dữ liệu `sneakers_store` có sáu bảng `users`, `categories`, `products`, `product_sizes`, `orders` và `order_details`. Tên bảng và cột dùng chữ thường và dấu gạch dưới, chẳng hạn `user_id` và `product_size_id`.
- **Tài khoản và giỏ hàng** sử dụng Cookie Authentication với hai vai trò `Admin` và `Customer`, BCrypt để băm mật khẩu và Session để lưu giỏ hàng.

| Vị trí | Vai trò |
| --- | --- |
| [Program.cs](Program.cs) | Điểm khởi động và cấu hình dịch vụ, cơ sở dữ liệu, phiên làm việc và xác thực |
| [Controllers/](Controllers/) | Nhận yêu cầu từ phía cửa hàng. Các controller quản trị nằm trong [Controllers/Admin/](Controllers/Admin/) |
| [Models/](Models/) | Chứa các lớp dữ liệu, ViewModel và mã ánh xạ tới SQL Server |
| [Services/](Services/) | Xử lý nghiệp vụ giỏ hàng, đơn hàng, mật khẩu và hình ảnh |
| [Views/](Views/) | Chứa các trang Razor cho khách hàng và quản trị viên |
| [wwwroot/](wwwroot/) | Chứa CSS, JavaScript, hình ảnh và thư viện giao diện |
| [Database/](Database/) | Chứa script khởi tạo và script đổi tên bảng, cột cho dữ liệu cũ |

## Cài đặt và chạy trên Windows

### 1. Chuẩn bị môi trường

Cài **.NET 10 SDK** và **SQL Server LocalDB** hoặc SQL Server 2019 trở lên. Nếu dùng Visual Studio, chọn phiên bản hỗ trợ .NET 10 và cài nhóm công cụ **ASP.NET and web development**. Có thể dùng SQL Server Management Studio (SSMS) để chạy script hoặc khôi phục bản sao lưu. Lần đầu tải các gói NuGet cần kết nối Internet.

Sao chép toàn bộ thư mục dự án để giữ tệp `WebsiteBanGiay.sln` ở thư mục gốc và mã nguồn trong `WebsiteBanGiay/`, bao gồm `wwwroot`. Mở terminal tại thư mục gốc chứa solution và chạy các lệnh sau. Kết quả của lệnh đầu cần có SDK phiên bản `10.0.x`.

```powershell
dotnet --list-sdks
dotnet restore WebsiteBanGiay.sln
dotnet build WebsiteBanGiay.sln
```

### 2. Kết nối cơ sở dữ liệu

Theo [appsettings.json](appsettings.json), ứng dụng mặc định dùng instance LocalDB `MSSQLLocalDB` và xác thực Windows. Có thể kiểm tra instance hoặc khởi động lại bằng các lệnh sau.

```powershell
SqlLocalDB info
SqlLocalDB start MSSQLLocalDB
```

Nếu dùng instance khác, đặt giá trị `ConnectionStrings:Shop` qua User Secrets trong môi trường Development. Thay phần trong dấu ngoặc nhọn bằng chuỗi kết nối tương ứng với máy chạy.

```powershell
dotnet user-secrets set "ConnectionStrings:Shop" "<chuỗi kết nối SQL Server>" --project WebsiteBanGiay/WebsiteBanGiay.csproj
```

Với cơ sở dữ liệu mới, có hai cách chuẩn bị:

- **Khởi tạo khi chạy ứng dụng.** Profile `WebsiteBanGiay` bật cấu hình Development để tạo bảng bằng `EnsureCreated` khi cơ sở dữ liệu chưa có bảng. Ứng dụng thêm dữ liệu mẫu khi cả danh mục và sản phẩm đều trống.
- **Khởi tạo bằng SSMS.** Kết nối instance đích, chạy [WebsiteBanGiay.sql](Database/WebsiteBanGiay.sql) một lần để tạo `sneakers_store`, sau đó kiểm tra chuỗi kết nối của ứng dụng.

Dữ liệu ban đầu gồm 4 danh mục, 13 sản phẩm và 65 dòng tồn kho theo cỡ. Nếu đã có dữ liệu từ một bản cài đặt, hãy dùng bản sao lưu để chuyển dữ liệu. `EnsureCreated` dùng cho lần tạo cấu trúc ban đầu, còn cơ sở dữ liệu phiên bản cũ cần bước nâng cấp riêng.

### 3. Khởi động ứng dụng

Trong Visual Studio, mở [WebsiteBanGiay.sln](../WebsiteBanGiay.sln) ở thư mục gốc, chọn `WebsiteBanGiay` làm Startup Project và chọn profile **WebsiteBanGiay**. Nhấn **F5** để gỡ lỗi hoặc **Ctrl + F5** để chạy trực tiếp.

Để chạy từ terminal, dùng lệnh dưới đây tại thư mục gốc.

```powershell
dotnet run --project WebsiteBanGiay/WebsiteBanGiay.csproj --launch-profile WebsiteBanGiay
```

Mở địa chỉ ở dòng `Now listening on`. Cổng mặc định là [http://localhost:5187](http://localhost:5187). Nhấn **Ctrl + C** trong terminal để dừng ứng dụng.

### 4. Đăng nhập và thử đặt hàng

Khách hàng có thể tạo tài khoản bằng nút **Đăng ký**. Tài khoản quản trị mẫu dùng email `adminsneakers@gmail.com` và mật khẩu tại khóa `Demo:AdminPassword` trong [appsettings.Development.json](appsettings.Development.json). Ứng dụng tạo tài khoản này khi khởi động nếu email cấu hình chưa tồn tại. Với dữ liệu đã có, tài khoản tiếp tục dùng mật khẩu đã lưu ngay cả khi giá trị cấu hình thay đổi.

1. Đăng nhập bằng tài khoản khách hàng, mở trang chi tiết một mẫu giày, chọn cỡ còn hàng và số lượng.
2. Thêm vào giỏ, kiểm tra mặt hàng và tổng tiền rồi điền địa chỉ giao hàng, chọn phương thức thanh toán.
3. Xác nhận đơn và mở **Đơn hàng của tôi** để xem mã đơn và trạng thái.
4. Đăng nhập khu quản trị, mở đơn vừa tạo rồi lần lượt chuyển sang **Đang giao** và **Hoàn thành** để xem đơn được tính vào doanh thu.

### Các tùy chọn Development

| Khóa trong cấu hình | Thiết lập mặc định trong Development |
| --- | --- |
| `Demo:InitializeDatabase` | `true`, tạo cơ sở dữ liệu và bảng khi cần |
| `Demo:SeedCatalog` | `true`, thêm danh mục và sản phẩm mẫu khi cả hai bảng đều trống |
| `Demo:EmailOnlyPasswordReset` | `true`, bật quy trình đặt lại mật khẩu bằng email dành cho môi trường phát triển |
| `Demo:AdminEmail`, `Demo:AdminPassword` | Thông tin dùng để tạo tài khoản quản trị ban đầu |

Khi quy trình đặt lại mật khẩu dành cho môi trường phát triển được bật, bước nhập địa chỉ email cấp token dùng một lần, hết hạn sau 10 phút. Cấu hình mặc định ở các môi trường khác tắt quy trình này.

## Di chuyển dữ liệu và hình ảnh

Sao lưu cơ sở dữ liệu ở máy nguồn, khôi phục trên SQL Server của máy đích rồi cập nhật `ConnectionStrings:Shop`. Sao chép cùng phiên bản mã nguồn và thư mục `wwwroot` để giữ các ảnh mà cơ sở dữ liệu đang tham chiếu.

Ảnh do quản trị viên tải lên nằm trong `wwwroot/images/products/uploads/`. Ứng dụng kiểm tra định dạng, chỉ nhận JPG, JPEG hoặc PNG tối đa 2 MB và tự đặt tên tệp. Thư mục `uploads` được loại trừ trong `.gitignore`, nên cần sao chép riêng khi chuyển dự án qua Git. Sau khi chạy trên máy mới, mở danh sách và chi tiết sản phẩm để kiểm tra dữ liệu và hình ảnh.

### Nâng cấp từ cơ sở dữ liệu `WebsiteBanGiay`

1. Dừng ứng dụng và sao lưu cơ sở dữ liệu cũ.
2. Khôi phục bản sao lưu thành `sneakers_store`. Nếu vẫn dùng cùng máy chủ, đặt tệp dữ liệu và tệp nhật ký ở đường dẫn riêng để giữ bản gốc.
3. Trên cơ sở dữ liệu vừa khôi phục, chạy [UpgradeSnakeCase.sql](Database/UpgradeSnakeCase.sql) để đổi tên bảng, cột và các đối tượng liên quan trong cùng một giao dịch. Sau đó đối chiếu số bản ghi với bản gốc.
4. Kiểm tra chuỗi kết nối, bao gồm giá trị từ User Secrets hoặc biến môi trường nếu có, rồi chạy lại ứng dụng.

## Xử lý sự cố thường gặp

| Hiện tượng | Cách kiểm tra |
| --- | --- |
| Terminal báo thiếu .NET SDK | Cài .NET 10 SDK, mở lại terminal và kiểm tra bằng `dotnet --list-sdks` |
| Không khôi phục được gói NuGet | Kiểm tra kết nối mạng rồi chạy lại `dotnet restore WebsiteBanGiay.sln` |
| Lỗi kết nối SQL Server | Kiểm tra instance, quyền truy cập và `ConnectionStrings:Shop`. Với LocalDB, xem trạng thái bằng `SqlLocalDB info` |
| Lỗi thiếu bảng dữ liệu | Kiểm tra ứng dụng đang trỏ tới đúng cơ sở dữ liệu và đã thực hiện bước khởi tạo hoặc khôi phục tương ứng |
| Cổng đã có ứng dụng dùng | Dừng phiên chạy cũ hoặc sửa cổng trong [launchSettings.json](Properties/launchSettings.json) rồi chạy lại |
| Không đăng nhập được bằng tài khoản quản trị mẫu | Kiểm tra profile Development và các khóa cấu hình tạo tài khoản. Với cơ sở dữ liệu khôi phục, dùng mật khẩu đã lưu của tài khoản |
| Nhận mã `429` khi thao tác tài khoản | Chờ khoảng 2 phút trước khi thử lại vì các yêu cầu này được giới hạn theo địa chỉ truy cập |
| Ảnh sản phẩm bị thiếu sau khi chuyển máy | Kiểm tra các tệp trong `wwwroot`, nhất là thư mục `uploads` đi kèm dữ liệu đã khôi phục |
| Tải ảnh sản phẩm thất bại | Kiểm tra kiểu tệp, kích thước tối đa 2 MB và quyền ghi vào thư mục ảnh |
