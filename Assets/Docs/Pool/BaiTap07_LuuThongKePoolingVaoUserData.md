# Bài tập 07: Lưu thống kê pooling vào `UserData`

## Mục tiêu
- Mở rộng `UserData` để lưu thống kê gameplay liên quan đến pool.
- Kết hợp `PoolManager`, `Game.Update` và hệ thống save hiện có.

## Cấu trúc dữ liệu liên quan
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`GameData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameData.cs)

## Yêu cầu
Thêm vào `UserData` ít nhất 3 trường mới:
- `int totalPoolSpawn`
- `int totalPoolReturn`
- `int maxActiveFromPool`

Sau đó tạo một bài test:
- Spawn object định kỳ bằng `Game.Update`
- Mỗi lần gọi `PoolManager.Instance.Get(...)`, tăng `totalPoolSpawn`
- Mỗi lần object quay về pool, tăng `totalPoolReturn`
- Theo dõi số object active cùng lúc lớn nhất và lưu vào `maxActiveFromPool`

Khi dừng Play:
- Dữ liệu đã được lưu
- Chạy lại game vẫn đọc được thống kê cũ

## Gợi ý
- `OnDisable()` của object pooled có thể là nơi tốt để tăng `totalPoolReturn`.
- Gọi `Game.Data.Save<UserData>()` ở thời điểm phù hợp để quan sát dữ liệu dễ hơn.

## Thách thức nâng cao
- In ra tỉ lệ tái sử dụng, ví dụ `totalPoolReturn / totalPoolSpawn`.

## Mức độ
Trung bình
