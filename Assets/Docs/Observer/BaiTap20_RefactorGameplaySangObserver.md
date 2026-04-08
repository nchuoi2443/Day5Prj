# Bài tập 20: Refactor một flow gameplay sang `Observer`

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)

## Đề bài
Chọn một flow gameplay bất kỳ trong game mẫu, ví dụ:
- spawn coin rồi nhặt coin
- countdown rồi nhận thưởng
- bật tắt settings rồi cập nhật audio

Sau đó refactor flow đó sang hướng dùng `Observer`.

Yêu cầu:
- mô tả kiến trúc trước khi refactor
- mô tả kiến trúc sau khi refactor
- chỉ ra class nào bớt coupling sau khi chuyển sang Observer
- nêu những phần nào vẫn không nên đưa vào `Observer`
- đánh giá xem sau khi refactor, code có thực sự tốt hơn hay chỉ phức tạp hơn

## Mức độ
Vận dụng cao
