# Crystal Reports: nhập xuất kho theo tháng

Project có nút **Báo cáo → Crystal**, nguồn dữ liệu [BaoCao.xsd](../baitaplon/Reports/Crystal/BaoCao.xsd) và mã xuất PDF qua Crystal Runtime. Chưa có mẫu `.rpt` vì máy phát triển chưa cài SAP Crystal Reports Designer. Nút PDF thường không cần SAP.

1. Cài **SAP Crystal Reports, developer version for Microsoft Visual Studio**. Runtime trên máy chạy phải khớp phiên bản và kiến trúc tiến trình (x86 hoặc x64).
2. Tạo Crystal Report mới trong Visual Studio. Trong **Database Expert**, chọn nguồn ADO.NET/XML từ `baitaplon/Reports/Crystal/BaoCao.xsd` và thêm bảng `BaoCao`.
3. Đặt các trường `Cot0`, `Cot1`, `Cot2`, `Cot3` ở phần Details; đặt tiêu đề cột tương ứng: **Tháng**, **Tổng nhập**, **Tổng xuất**, **Chênh lệch**.
4. Lưu mẫu tại `baitaplon/Reports/Crystal/template.rpt`, build lại. Project tự chép mẫu vào thư mục chạy. Mở **Báo cáo**, chọn năm bằng ô **Từ ngày**, bấm **Xem** rồi bấm **Crystal** để xuất PDF.
