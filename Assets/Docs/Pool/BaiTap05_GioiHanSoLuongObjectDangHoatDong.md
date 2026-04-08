# Bài tập 05: Giới hạn số lượng object đang hoạt động

## Mục tiêu
- Quản lý object đang dùng khi kết hợp pool và update dùng chung.
- Tránh spam quá nhiều object cùng lúc trong scene.

## Cấu trúc liên quan
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)

## Yêu cầu
Tạo một spawner chỉ cho phép tối đa `5` object đang active cùng lúc.

Bạn cần:
- Dùng `Game.Update` để spawn định kỳ
- Tự lưu danh sách hoặc bộ đếm object đang active
- Khi đủ 5 object, tạm dừng spawn
- Khi có object `SetActive(false)` và quay lại pool, cho phép spawn tiếp

## Gợi ý
- Có thể lưu `List<GameObject> activeObjects`.
- Trước mỗi lần spawn, dọn các phần tử đã bị inactive khỏi danh sách.
- Đây là bài tập quản lý phía người dùng pool, chưa cần sửa `PoolManager`.

## Kết quả mong đợi
- Scene không bao giờ có quá 5 object đang hoạt động.
- Người học phân biệt được object đang ở pool và object đang được dùng.

## Mức độ
Trung bình
