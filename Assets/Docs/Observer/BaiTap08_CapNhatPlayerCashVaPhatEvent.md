# Bài tập 08: Cập nhật `playerCash` và phát event

## Mục tiêu
- Vận dụng `Observer` vào dữ liệu thật trong [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs).
- Tách việc đổi dữ liệu và việc cập nhật UI.

## Tệp liên quan
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Bối cảnh
`playerCash` là dữ liệu nhiều nơi cùng quan tâm. Nếu cộng trừ tiền ở nhiều chỗ và chỗ nào cũng gọi thẳng UI thì code sẽ nhanh rối.

## Yêu cầu
Viết hoặc thiết kế một hàm:

```csharp
public void SetPlayerCash(int newCash)
```

Yêu cầu của hàm:
- cập nhật `playerCash`
- chỉ phát event khi giá trị thực sự thay đổi
- gọi `Observer.Instance.Notify("PLAYER_CASH_CHANGED", newCash)`
- nếu dự án có save data thì chỉ save sau khi đã cập nhật thành công

## Gợi ý
- Không nên để quá nhiều nơi sửa `playerCash` trực tiếp.
- Có thể làm một manager như `UserDataManager` hoặc thêm một lớp bọc quanh `UserData`.
- Hãy nghĩ thêm một hàm `AddCash(int amount)` để tránh nơi khác tự tính toán lung tung.

## Câu hỏi mở
- Nếu `newCash` âm thì nên xử lý thế nào.
- Nếu giá trị không đổi, có nên vẫn save data không.

## Kết quả mong đợi
- Có một điểm trung tâm để đổi tiền người chơi.
- Mọi UI và monitor có thể cập nhật qua event thay vì bị gọi trực tiếp.

## Mức độ
Vận dụng
