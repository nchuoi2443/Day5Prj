# Bài tập 15: Hệ thống coin hoàn chỉnh bằng `Observer`

## Mục tiêu
- Tổng hợp kiến thức `Observer`, `PoolManager`, `UserData`, `GameUpdate`.
- Xây một bài hoàn chỉnh có tính hệ thống và có thể mở rộng tiếp.

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)

## Bối cảnh
Game có coin spawn định kỳ, người chơi nhặt coin để tăng tiền, UI cash phải đổi ngay, và monitor cần thống kê số coin đang hoạt động. Đây là một bài rất phù hợp để luyện kiến trúc event-driven.

## Yêu cầu
Thiết kế một flow hoàn chỉnh gồm các thành phần:
- `GameUpdate` tạo nhịp spawn
- `PoolManager` sinh coin từ pool
- `CoinPickup` xử lý việc nhặt coin
- một data manager hoặc lớp tương đương cập nhật `UserData.playerCash`
- `CashTextView` cập nhật UI
- `GameplayMonitor` ghi log thống kê

Danh sách event gợi ý:
- `TIME_TICK`
- `POOL_OBJECT_GET`
- `POOL_OBJECT_RETURNED`
- `PLAYER_CASH_CHANGED`

Yêu cầu kiến trúc:
- gameplay không gọi trực tiếp UI cash
- monitor không phụ thuộc vào coin pickup
- nơi cập nhật tiền là một điểm trung tâm
- listener phải đăng ký và hủy đăng ký đúng vòng đời

## Gợi ý
- Chia thành các vai trò nhỏ để mỗi class chỉ làm một việc.
- `GameUpdate` dùng để tạo nhịp, `Observer` dùng để phát sự kiện giữa các hệ.
- Hãy nghĩ thêm tới trường hợp coin bị disable ngoài ý muốn hoặc UI bật tắt nhiều lần.

## Câu hỏi mở
- Trong flow này, thành phần nào dễ bị coupling nhất nếu thiết kế không cẩn thận.
- Nếu sau này thêm reward popup hoặc analytics, bạn sẽ nối chúng vào đâu.

## Kết quả mong đợi
- Tạo được một mini-architecture event-driven rõ ràng.
- Hiểu được lợi ích thật sự của `Observer` khi nhiều hệ thống cùng liên kết với nhau.

## Mức độ
Vận dụng cao
