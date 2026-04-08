# Bài tập 03: Tránh đăng ký trùng task

## Mục tiêu
- Hiểu vai trò của `tasks.Contains(task)` trong `AddTask`.
- Biết cách tránh một hàm bị gọi nhiều lần mỗi frame khi nhiều nơi cùng đăng ký.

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
Làm một bài test:
- Gọi `Game.Update.AddTask(PrintHello)` 3 lần liên tiếp
- Kiểm tra Console xem hàm `PrintHello` mỗi frame chạy mấy lần

Sau đó:
- Tạm thời bỏ dòng `if (tasks.Contains(task)) return;`
- Chạy lại để so sánh kết quả

## Gợi ý
- Bài này để học cơ chế chống duplicate.
- Bạn nên test trong một branch riêng hoặc nhớ phục hồi code sau khi thử nghiệm.

## Câu hỏi
- Nếu một task bị add trùng 3 lần, hệ thống sẽ gặp tác động gì?
- Trong game thực tế, duplicate update có thể gây ra lỗi gì cho UI, animation, countdown?

## Kết quả mong đợi
- Hiểu rõ `List<Action> tasks` đang được dùng như bộ nhớ để quản lý task đã đăng ký.
- Hiểu lý do tồn tại check duplicate.

## Mức độ
Trung bình
