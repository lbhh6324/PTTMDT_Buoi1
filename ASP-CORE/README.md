# CINEPATH – Website Bán Phim (ASP.NET Core MVC)

Bài tập cá nhân môn **Phát triển ứng dụng Thương mại điện tử** (Lớp `26C3INF50902701`).
- **Sinh viên thực hiện:** Lữ Bích Hà – MSSV: `88242020347`
- **Website trực tuyến:** http://cinepath.somee.com

## 1. Mục tiêu website
Xây dựng website thương mại điện tử hoàn chỉnh cho cửa hàng bán phim **CINEPATH**, hỗ trợ khách hàng duyệt phim theo thể loại, xem chi tiết, thêm vào giỏ hàng, đặt hàng và theo dõi lịch sử đơn hàng; đồng thời cung cấp chức năng quản lý sản phẩm và thể loại (CRUD) kết nối SQL Server.

## 2. Công nghệ sử dụng
- **Framework:** ASP.NET Core MVC (.NET 10, LTS)
- **ORM:** Entity Framework Core (Code-First & Migrations)
- **Cơ sở dữ liệu:** Microsoft SQL Server (triển khai trên Somee)
- **Xác thực:** ASP.NET Core Identity
- **Giao diện:** Razor Views, Bootstrap 5, HTML/CSS/JavaScript
- **Triển khai & công cụ:** Visual Studio Code, Somee Hosting (IIS)

## 3. Chức năng chính
- Đăng ký, đăng nhập, xác nhận tài khoản và đăng xuất người dùng.
- Quản lý thể loại (`Genres`) và sản phẩm phim (`Movies`): Thêm, xem, sửa, xóa (CRUD) kèm ràng buộc kiểm tra dữ liệu (`Validation`).
- Tải lên hình ảnh sản phẩm lưu trong `wwwroot/images` (gắn tiền tố GUID, có xử lý ảnh mặc định).
- Giỏ hàng lưu bằng Session (`CINEPATH_CART`): thêm, cập nhật số lượng, xóa sản phẩm, tính tổng tiền và hiển thị biểu tượng đếm số lượng trên thanh điều hướng.
- Checkout: nhập thông tin giao hàng, lưu hóa đơn (`HoaDons`), chi tiết hóa đơn (`ChiTietHoaDons`), thông tin giao hàng (`ShippingDetails`) và xem lịch sử đơn hàng (`MyOrders`).

## 4. Cấu trúc thư mục
```text
ASP-CORE/
├── README.md
├── SourceCode/
│   └── 88242020347_LuBichHa/   # Mã nguồn ASP.NET Core MVC
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
    └── images/                 # Ảnh minh chứng
