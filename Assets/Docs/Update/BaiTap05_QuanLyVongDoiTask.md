# Bài tập 05: Quản lý vòng đời task khi dùng chung Update

## Mục tiêu
- Phân tích sâu hơn về quản lý task trong hệ thống update dùng chung.
- Hiểu rủi ro của `RemoveAllTask()` và cách sử dụng an toàn.

## Đoạn code liên quan
```csharp
public void RemoveAllTask()
{
    onUpdate = null;
    tasks.Clear();
}
```

## Yêu cầu
Phân tích và giải quyết tình huống sau:

Có 4 hệ thống cùng dùng `Game.Update`:
- UI Timer
- Enemy Patrol
- Daily Reward Countdown
- Popup Animation

Khi đóng `Popup`, một lập trình viên gọi `RemoveAllTask()`.

Hãy làm 3 việc:
- Giải thích vì sao đây là vấn đề
- Mô tả bug có thể xảy ra cho 3 hệ thống còn lại
- Đề xuất cách sửa thiết kế để chỉ hủy task của popup, không ảnh hưởng hệ thống khác

## Gợi ý
- `RemoveAllTask()` xóa toàn bộ callback đang dùng chung trong game.
- Trong hệ thống dùng chung, mỗi module nên tự giữ reference task của chính nó.
- Cách dùng an toàn hơn thường là `AddTask(MyTask)` khi bắt đầu và `RemoveTask(MyTask)` khi kết thúc.

## Thách thức nâng cao
Đề xuất một API tốt hơn cho `GameUpdate`, ví dụ:
- Cho phép đăng ký task theo nhóm
- Hoặc trả về một token/delegate handle để dễ hủy đúng task

## Kết quả mong đợi
- Người học hiểu được vấn đề thiết kế khi nhiều hệ thống dùng chung một `Update`.
- Phân biệt được khi nào dùng `RemoveTask`, khi nào cần tránh `RemoveAllTask`.

## Mức độ
Khó
