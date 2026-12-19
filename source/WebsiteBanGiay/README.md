# ASPNET-DK24TTK8-NguyenThiNhatMinh-WebsiteBanGiay
# Sneakers · Website bán giày

Sneakers là đồ án xây dựng website bán giày bằng ASP.NET Core MVC. Khách có thể tìm giày, chọn kích cỡ và theo dõi đơn đã đặt. Cửa hàng có khu quản trị riêng để cập nhật sản phẩm, theo dõi tồn kho và xử lý đơn hàng.

## Thông tin sinh viên thực hiện

| Thông tin | Nội dung |
| --- | --- |
| Tên | Nguyễn Thị Nhật Minh |
| Lớp | DK24TTK8 |
| Mã sinh viên | 170124921 |
| Email | minhntn100989@tvu-onschool.edu.vn |

## Cài đặt và chạy trên Windows

### Chuẩn bị

Cài **.NET 10 SDK** và **SQL Server LocalDB** hoặc một phiên bản SQL Server phù hợp. Lần đầu khôi phục các gói NuGet cần có kết nối Internet.

Giải nén toàn bộ tệp ZIP trước khi mở dự án. Nếu nhận riêng tệp solution và gói mã nguồn, hãy giải nén sao cho thư mục chứa `WebsiteBanGiay.csproj` nằm ngay bên dưới thư mục chứa `WebsiteBanGiay.sln`.

### Kết nối cơ sở dữ liệu

Mở `appsettings.json` trong thư mục chứa tệp dự án và kiểm tra mục `ConnectionStrings`, khóa `Shop`.

- **LocalDB** — Giữ nguyên cấu hình nếu tên phiên bản LocalDB trên máy trùng với tên trong chuỗi kết nối. Có thể dùng `SqlLocalDB info` để xem danh sách các phiên bản đã cài.
- **SQL Server Express hoặc SQL Server trên máy khác** — Điền tên máy chủ đang dùng vào trường `Server`. Nếu kết nối qua một phiên bản có tên riêng, dùng hai dấu gạch chéo ngược trong chuỗi JSON để biểu diễn một dấu gạch chéo ngược. Nếu kết nối qua TCP, dùng tên máy chủ và cổng do quản trị viên cung cấp, phân cách bằng dấu phẩy.
- **Xác thực** — Với xác thực Windows, tài khoản chạy ứng dụng cần có quyền truy cập cơ sở dữ liệu. Với xác thực SQL Server, đặt chuỗi kết nối đầy đủ qua biến môi trường `ConnectionStrings__Shop`, dùng thông tin đăng nhập được cấp và bỏ tùy chọn xác thực Windows. Mở ứng dụng từ phiên đã đặt biến. Không ghi mật khẩu vào mã nguồn.

### Khởi tạo dữ liệu

Chọn một trong các cách sau tùy theo tình trạng cơ sở dữ liệu.

- **Tạo mới tự động.** Chạy ứng dụng trong môi trường `Development` với cấu hình đi kèm. Nếu tài khoản có quyền tạo cơ sở dữ liệu và bảng, ứng dụng sẽ khởi tạo chúng trong lần chạy đầu. Dữ liệu sản phẩm ban đầu chỉ được thêm khi cả bảng danh mục và bảng sản phẩm đều trống.
- **Khởi tạo bằng SQL Server Management Studio.** Nếu tài khoản chạy ứng dụng thiếu quyền tạo bảng, nhờ quản trị viên chạy `WebsiteBanGiay.sql` một lần trên máy chủ đích và cấp quyền đọc, ghi. Kiểm tra tên cơ sở dữ liệu trong script và trường `Database` của chuỗi kết nối để bảo đảm ứng dụng dùng đúng dữ liệu.
- **Dùng lại dữ liệu có sẵn.** Kiểm tra cấu trúc các bảng trước khi kết nối. Ứng dụng không tự nâng cấp bảng cũ. Không chạy lại script khởi tạo trên cơ sở dữ liệu đã có bảng. Để thử nghiệm riêng, chọn tên cơ sở dữ liệu mới và dùng cách tạo tự động.

### Khởi động

**Visual Studio** — Dùng phiên bản hỗ trợ .NET 10 và cài thành phần **ASP.NET and web development**. Mở `WebsiteBanGiay.sln`, chọn cấu hình chạy `WebsiteBanGiay` rồi nhấn **F5**.

**PowerShell** — Tại thư mục chứa tệp solution, chạy lần lượt các lệnh sau.

~~~powershell
dotnet --list-sdks
dotnet restore WebsiteBanGiay.sln
dotnet build WebsiteBanGiay.sln --no-restore
dotnet run --project WebsiteBanGiay/WebsiteBanGiay.csproj --launch-profile WebsiteBanGiay
~~~

Nếu chỉ nhận được thư mục chứa tệp dự án, mở trực tiếp `WebsiteBanGiay.csproj` bằng Visual Studio hoặc chạy lệnh sau ngay tại thư mục đó.

~~~powershell
dotnet run --launch-profile WebsiteBanGiay
~~~

Trình duyệt sẽ mở theo cấu hình chạy. Nếu trình duyệt chưa mở, sao chép địa chỉ hiển thị sau dòng **Now listening on** vào thanh địa chỉ. Nhấn **Ctrl+C** để dừng ứng dụng trong PowerShell.

### Kiểm tra sau khi chạy

Mở trang chủ, chọn một cỡ giày còn hàng và thêm vào giỏ. Đăng ký tài khoản khách hàng để đặt đơn, sau đó đăng xuất và đăng nhập bằng tài khoản quản trị để kiểm tra đơn vừa tạo.

#### Tài khoản quản trị khi chạy lần đầu

| Thông tin | Giá trị |
| --- | --- |
| Email | `adminsneakers@gmail.com` |
| Mật khẩu | `Admin123@` |

Ứng dụng tạo tài khoản này trong môi trường phát triển nếu email trên chưa có trong cơ sở dữ liệu. Nếu tài khoản đã đổi mật khẩu, hãy dùng mật khẩu hiện tại. Chỉ dùng thông tin trên để chạy thử cục bộ.

### Xử lý sự cố

| Hiện tượng | Cách xử lý |
| --- | --- |
| Không tìm thấy dự án | Kiểm tra xem quá trình giải nén có tạo thêm một thư mục cùng tên giữa tệp solution và thư mục dự án hay không. |
| Thiếu SDK hoặc lỗi NuGet | Kiểm tra danh sách SDK, kết nối Internet và nguồn gói NuGet rồi chạy lại lệnh khôi phục. |
| Không kết nối được SQL Server | Kiểm tra dịch vụ, tên máy chủ, quyền đăng nhập và các cấu hình có thể ghi đè chuỗi kết nối như biến môi trường hoặc User Secrets. |
| Không có dữ liệu ban đầu | Kiểm tra môi trường đang chạy, cơ sở dữ liệu đang kết nối và hai tùy chọn `InitializeDatabase`, `SeedCatalog` trong cấu hình phát triển. |
| Cổng đang được sử dụng | Dừng phiên chạy trước hoặc chọn cổng trống trong `Properties/launchSettings.json`, chạy lại và mở địa chỉ mới được thông báo. |
| Thiếu ảnh hoặc kiểu dáng | Kiểm tra thư mục `wwwroot` và các thư mục con đã được giải nén đầy đủ. |

## Chức năng

| Người dùng | Thao tác trên hệ thống |
| --- | --- |
| Khách vãng lai | Duyệt danh sách giày theo trang, tìm theo tên, lọc theo danh mục và khoảng giá, sắp xếp, xem chi tiết và thêm vào giỏ |
| Khách hàng | Đăng ký, đăng nhập, cập nhật hồ sơ và đổi mật khẩu. Khi đã đăng nhập, khách có thể đặt hàng, xem lịch sử và hủy đơn của mình khi đơn còn chờ xác nhận |
| Quản trị viên | Quản lý danh mục, sản phẩm, hình ảnh, tồn kho theo cỡ, đơn hàng và tài khoản khách hàng. Trang tổng quan hiển thị số đơn theo trạng thái, doanh thu và năm sản phẩm bán chạy |

Khách có thể thanh toán khi nhận hàng hoặc chọn chuyển khoản. Với chuyển khoản, cửa hàng tự xác nhận khoản tiền nhận được.

Đơn mới ở trạng thái **Chờ xác nhận**. Quản trị viên có thể chuyển đơn sang **Đang giao**, rồi **Hoàn thành**, hoặc hủy đơn khi còn **Chờ xác nhận** hoặc **Đang giao**. **Hoàn thành** và **Đã hủy** là hai trạng thái kết thúc.

Ứng dụng kiểm tra lại giá và số lượng của từng cỡ lúc xác nhận đặt hàng. Đơn hàng và số lượng trừ kho được ghi trong cùng một giao dịch. Khi hủy đơn hợp lệ, số lượng được trả về đúng cỡ. Trang tổng quan chỉ cộng doanh thu từ đơn hoàn thành và dùng ngày đặt hàng theo giờ Việt Nam để xác định tháng thống kê.

