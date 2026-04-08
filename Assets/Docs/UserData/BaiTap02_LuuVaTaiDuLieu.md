# Bài tập 02: Lưu và tải dữ liệu người chơi

## Mục tiêu
- Hiểu mối quan hệ giữa `UserData`, `SavePlayerPrefs`, `GameData` và `GameManager`.
- Luyện với cấu trúc class kế thừa và cơ chế save/load bằng `PlayerPrefs`.

## Cấu trúc dữ liệu liên quan
- `UserData : SavePlayerPrefs`
- `Game.Data.Load<UserData>()`
- `Game.Data.Save<UserData>()`

## Yêu cầu
Viết một tình huống test nhỏ:
- Tăng `playerCash` thêm `100` khi game bắt đầu.
- Gọi hàm save để lưu lại.
- Tắt game và mở lại để kiểm tra dữ liệu còn tồn tại.

## Gợi ý
- Bạn có thể sửa hàm `Start()` trong [`GameManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/GameManager.cs).
- Thử log giá trị trước và sau khi cộng tiền.
- Tìm hiểu tại sao `UserData` không cần tự viết `Load()` và `Save()`.

## Câu hỏi mở rộng
- Nếu xóa key trong `PlayerPrefs`, điều gì sẽ xảy ra ở lần mở game tiếp theo?
- Vì sao `SavePlayerPrefs.Load()` lại gọi `Save()` khi chưa có key?

## Kết quả mong đợi
- Người học hiểu rõ luồng dữ liệu:
  `GameManager -> Game.Data.Load<UserData>() -> SavePlayerPrefs.Load() -> PlayerPrefs`
- Dữ liệu vẫn còn sau khi tắt mở game.

## Mức độ
Dễ vừa
