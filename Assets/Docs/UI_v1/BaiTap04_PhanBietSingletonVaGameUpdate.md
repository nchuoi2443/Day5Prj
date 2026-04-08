# Bài tập 04: Phân biệt `Singleton` và `GameUpdate`

## Mục tiêu
- Hiểu `Singleton` là cách truy cập một đối tượng chung, không phải cơ chế cập nhật dữ liệu theo thời gian.
- Phân biệt vai trò của `Singleton` và [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs).

## Tệp liên quan
- [`Singleton.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Singleton.cs)
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)

## Bối cảnh
Người mới thường thấy `SomethingManager.Instance` và nghĩ rằng chỉ cần có `Singleton` là đủ để thay cho mọi kiểu cập nhật trong game. Trong khi đó, project còn có `GameUpdate` để chạy task theo nhịp frame.

## Yêu cầu
Viết phần so sánh ngắn cho các cặp ý sau:
- `Singleton.Instance` và `AddTask`
- manager giữ state và hệ thống chạy lặp theo frame
- hàm `SetCash()` gọi trực tiếp và một task chạy trong `Update`
- dữ liệu tĩnh theo trạng thái và dữ liệu thay đổi liên tục theo thời gian

Sau đó trả lời:
- Khi nào chỉ cần `Singleton`.
- Khi nào cần `GameUpdate`.
- Khi nào nên kết hợp cả hai.

## Gợi ý
- `Singleton` giúp tìm đúng nơi để gọi.
- `GameUpdate` giúp một đoạn code được chạy lặp.
- Một `Singleton` vẫn có thể đăng ký task vào `GameUpdate` nếu cần.

## Câu hỏi mở
- Nếu dùng `GameUpdate` chỉ để mỗi frame đọc `playerCash` rồi set text lại, có lãng phí không.
- Nếu chỉ dùng `Singleton` mà không có cơ chế nhịp thời gian, countdown hoặc timer sẽ đặt ở đâu.

## Kết quả mong đợi
- Phân biệt được hai khái niệm không cùng tầng trách nhiệm.
- Tránh nhầm `Singleton` là giải pháp thay thế cho mọi luồng cập nhật.

## Mức độ
Thông hiểu
