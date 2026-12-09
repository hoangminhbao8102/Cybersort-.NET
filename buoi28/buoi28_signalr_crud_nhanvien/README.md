# Buổi 28 · CRUD nhân viên realtime

Ứng dụng Blazor Server dùng .NET 10 và SignalR Client 10.0.0. Mỗi trang có một HubConnection C# đến /nhanvien-hub. Chỉ Hub gọi REST API của lớp. Blazor dùng script khởi động của framework. Project không có JavaScript tự viết.

## Chạy trên Windows

Cài .NET 10 SDK. Giải nén, mở terminal ngay trong thư mục chứa NhanVienRealtime.csproj và chạy:

    dotnet restore
    dotnet run --launch-profile NhanVienRealtime

Mở http://localhost:5190/nhan-vien. Có thể mở trực tiếp file .csproj trong Visual Studio hỗ trợ .NET 10, chọn profile NhanVienRealtime và nhấn Ctrl+F5. Máy chạy server cần truy cập được NuGet khi restore và https://svcy.myclass.vn/api/ khi dùng ứng dụng. Không cần tạo database.

## Đối chiếu mã nguồn

- Hubs/NhanVienHub.cs gọi năm endpoint, kiểm tra mã trùng, xử lý 404 và 204, rồi phát sự kiện bằng Clients.All. DELETE truyền maSinhVien.
- Models/DTO/NhanVienWSDTO.cs giữ sáu trường theo API, ràng buộc dữ liệu, quy tắc hệ số, xếp loại và định dạng tiền.
- Components/HubPage.cs mở kết nối sau lần render đầu, đăng ký handler trước StartAsync, cập nhật trên luồng render và đóng kết nối khi rời trang.
- Components/Pages/SignalR/CRUDNhanVien chứa ba trang và form dùng chung. Bản nháp chỉ được trang sửa đúng mã tiếp nhận. Trang gửi bỏ qua sự kiện nháp của chính nó.
- Chức vụ cũ ngoài ba lựa chọn chuẩn (ví dụ DEV) hiển thị cùng hệ số do API trả về. Chọn một chức vụ chuẩn để tự tính lại hệ số.

## Kiểm thử và quay video tối đa 2 phút

Dùng mã thử riêng vì API dùng chung. Mã 1234 dưới đây chỉ là ví dụ. Chuẩn bị trước các tab và thay bằng mã vừa tạo.

1. Mở danh sách ở A. Ở tab khác vào /them-nhan-vien, thử lương 500000 hoặc 50 giờ rồi bấm Thêm nhân viên. Form phải báo lỗi. Sửa thành 4960000, 100 giờ, chọn Trưởng phòng. Sau khi thêm, A xuất hiện dòng có tổng lương 9.920.000 đ và xếp loại Giỏi. Thử thêm lại cùng mã để kiểm tra lỗi trùng.
2. Mở /sua-nhan-vien/1234 ở B và C. Gõ tên mới ở B. C thay đổi ngay, A vẫn hiện tên đã lưu. Mở D sửa một mã thử khác và gõ ở D. B và C giữ nguyên.
3. Bấm Cập nhật ở B. B về danh sách, A và C hiện tên vừa lưu. Tìm theo tên hoặc xếp loại để kiểm tra bộ lọc.
4. Xoá ở A, thử Huỷ trước rồi mới xác nhận. Các bảng cùng mất dòng, C hiện “Nhân viên đã bị xoá.”. Mở lại URL của mã vừa xoá để kiểm tra thông báo “Không tìm thấy nhân viên.”.
5. Đối chiếu các mốc 80, 100 và 120 giờ tương ứng Khá, Giỏi và Xuất sắc. Dữ liệu cũ dưới 80 giờ xếp Trung bình, form yêu cầu 80–200 giờ khi lưu.

Theo PDF, branch nộp bài là buoi28_bt_signalr_nhanvien. Nộp link repo của bạn và video chạy kịch bản nhiều tab lên nhóm lớp.
