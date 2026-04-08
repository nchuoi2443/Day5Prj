# Bài tập 06: Coin pickup dùng pool và cập nhật `UserData`

## Mục tiêu
- Kết hợp pooling với dữ liệu người chơi trong [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs).
- Hiểu cách cập nhật dữ liệu game khi object pooled được thu thập.

## Cấu trúc dữ liệu liên quan
- `int playerCash` trong [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- `Game.Data.Load<UserData>()` trong [`GameManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/GameManager.cs)

## Yêu cầu
Làm một prefab coin:
- Spawn từ `PoolManager`
- Khi player chạm vào coin, tăng `playerCash` thêm `10`
- Sau khi nhặt, coin tự `SetActive(false)` để quay về pool

Sau mỗi lần nhặt:
- Gọi `Game.Data.Save<UserData>()`
- In ra `playerCash` mới trong Console

## Gợi ý
- Tạo script `CoinPickup`.
- Lấy `UserData` bằng `Game.Data.Load<UserData>()`.
- Có thể test bằng `OnMouseDown`, `OnTriggerEnter`, hoặc một nút debug đơn giản.

## Kết quả mong đợi
- Coin không bị `Destroy`.
- `playerCash` tăng dần và được lưu lại.

## Mức độ
Trung bình
