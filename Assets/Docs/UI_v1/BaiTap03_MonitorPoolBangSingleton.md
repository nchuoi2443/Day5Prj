# Bài tập 03: Làm monitor pool bằng `PoolManager.Instance`

## Mục tiêu
- Hiểu cách một màn hình debug hoặc monitor có thể hỏi dữ liệu trực tiếp từ `PoolManager`.
- Phân biệt cách pull dữ liệu trực tiếp với cách phát event khi object thay đổi trạng thái.

## Tệp liên quan
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)
- [`Singleton.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Singleton.cs)

## Bối cảnh
Bạn muốn làm một panel debug hiển thị:
- số lần gọi `Get`
- số lần object được trả về pool
- tên prefab đang được lấy nhiều nhất

Thay vì dùng `Observer`, bạn muốn `PoolManager` tự giữ các biến đếm và `DebugPoolView` đọc trực tiếp từ `PoolManager.Instance`.

## Yêu cầu
Đề xuất các biến nên thêm vào `PoolManager` hoặc `MyPool` để hỗ trợ UI monitor:
- tổng số lần lấy object
- tổng số lần trả object
- số object đang active của từng prefab

Sau đó mô tả:
- UI sẽ đọc dữ liệu ở `Update`, hay chỉ refresh khi mở panel
- dữ liệu nào phù hợp để đặt trong `PoolManager`
- dữ liệu nào không nên để UI tự tính

## Gợi ý
- `Get()` và `AddToPool(GameObject obj)` là hai điểm thay đổi trạng thái quan trọng.
- Với cách không dùng event, UI thường phải chủ động hỏi lại dữ liệu.
- Nếu monitor refresh mỗi frame, hãy nghĩ đến chi phí và độ trễ chấp nhận được.

## Câu hỏi mở
- Nếu object bị destroy mà không quay lại pool, số liệu nào có thể lệch.
- Nếu sau này cần nhiều UI khác nhau cùng xem pool, cách đọc trực tiếp có còn gọn không.

## Kết quả mong đợi
- Hình dung được một monitor đơn giản chỉ dùng `PoolManager.Instance`.
- Nhận ra cách làm này phù hợp cho debug nhỏ, nhưng dễ phình coupling khi mở rộng.

## Mức độ
Vận dụng
