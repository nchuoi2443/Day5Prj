# Bài tập 16: Hệ thống achievement bằng `Observer`

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)

## Đề bài
Thiết kế một hệ thống achievement theo hướng event-driven.

Hệ thống cần theo dõi các điều kiện sau:
- người chơi đạt `100` coin
- người chơi nhặt đủ `10` coin object
- người chơi bật lại `soundOn` sau khi từng tắt

Yêu cầu:
- chỉ dùng `Observer` để nhận các thay đổi cần thiết
- không cho `AchievementManager` gọi trực tiếp vào gameplay hoặc UI
- mỗi achievement chỉ mở khóa một lần
- khi achievement mở khóa, phát tiếp một event mới để popup hoặc UI khác có thể tự hiển thị

## Mức độ
Vận dụng cao
