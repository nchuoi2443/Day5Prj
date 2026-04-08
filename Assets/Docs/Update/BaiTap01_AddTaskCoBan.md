# Bài tập 01: Đăng ký một task vào Game.Update

## Mục tiêu
- Hiểu vai trò của `AddTask(Action task)` trong [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Core/GameUpdate.cs).
- Biết cách dùng chung một `Update` trung tâm thay vì mỗi script tự tuần hoàn riêng.

## Đoạn code liên quan
```csharp
public void AddTask(Action task)
{
    if (tasks.Contains(task)) return;
    onUpdate += task;
    tasks.Add(task);
}
```

## Yêu cầu
Tạo một script test, ví dụ `UpdateDemo`, có 1 hàm:
- `PrintHello()`

Trong `Start()`:
- Đăng ký `PrintHello` vào `Game.Update.AddTask(...)`

Kết quả:
- Mỗi frame, Console in ra một dòng log.

## Gợi ý
- Có thể gọi bằng `Game.Update.AddTask(PrintHello);`
- Đặt script vào một object trong scene để dễ quan sát.

## Câu hỏi
- Vì sao `AddTask` nhận `Action` mà không nhận tên hàm dạng string?
- Khi thêm hàm vào `onUpdate`, điều gì sẽ xảy ra trong `Update()` của `GameUpdate`?

## Mức độ
Dễ
