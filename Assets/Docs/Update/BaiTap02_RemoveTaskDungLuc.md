# Bài tập 02: Hủy task đúng lúc

## Mục tiêu
- Hiểu tại sao phải `RemoveTask` khi không cần cập nhật nữa.
- Nhận ra rủi ro khi dùng chung `Game.Update` mà quên hủy task.

## Đoạn code liên quan
```csharp
public void RemoveTask(Action task)
{
    if (tasks.Remove(task)) onUpdate -= task;
}
```

## Yêu cầu
Tạo script `CountDownUpdate`:
- Có biến `int frameCount`
- Mỗi frame tăng `frameCount`
- Khi `frameCount >= 60`, tự động gọi `Game.Update.RemoveTask(UpdateCounter)`

## Gợi ý
- Đăng ký task trong `OnEnable()` hoặc `Start()`
- Hủy task sau 60 frame để log không chạy mãi
- Thử log `frameCount` để thấy task dừng lại đúng thời điểm

## Câu hỏi
- Nếu không gọi `RemoveTask`, task sẽ tiếp tục chạy đến bao giờ?
- Vì sao `tasks.Remove(task)` trả về `true` thì mới nên `onUpdate -= task`?

## Kết quả mong đợi
- Task tự dừng sau 60 frame.
- Người học hiểu rõ add và remove phải đi cùng nhau.

## Mức độ
Dễ vừa
