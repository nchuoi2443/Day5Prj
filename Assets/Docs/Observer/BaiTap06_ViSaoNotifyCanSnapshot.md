# Bài tập 06: Vì sao `Notify` cần snapshot danh sách callback

## Mục tiêu
- Hiểu lý do `Notify` trong [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs) duyệt trên một bản copy.
- Nhận diện lỗi runtime khi collection bị sửa trong lúc đang được duyệt.

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Bối cảnh
Một listener có thể tự `RemoveObserver` sau khi nhận event đầu tiên. Một listener khác có thể đăng ký thêm callback mới trong lúc đang xử lý event cũ.

## Yêu cầu
Giải thích rõ các ý sau:
- Vì sao `foreach` trực tiếp trên `HashSet<CallBackObserver>` có thể gây lỗi.
- Vì sao `new List<CallBackObserver>(listObserver)` giúp an toàn hơn.
- Trong tình huống nào lỗi `InvalidOperationException` sẽ xuất hiện.
- Ưu và nhược điểm của việc snapshot trước khi duyệt.

Viết thêm một ví dụ nhỏ bằng lời hoặc pseudo-code về listener tự unsubscribe khi nhận `PLAYER_CASH_CHANGED`.

## Gợi ý
- Hãy nghĩ đến việc collection bị thay đổi khi vòng `foreach` chưa chạy xong.
- Snapshot làm tăng một chút chi phí tạo list, nhưng đổi lại giữ được tính ổn định khi notify.

## Câu hỏi mở
- Nếu có hàng nghìn listener, snapshot mỗi lần có còn ổn không.
- Có cách nào khác để xử lý mutation trong lúc notify ngoài snapshot không.

## Kết quả mong đợi
- Hiểu đây là vấn đề hành vi runtime thực tế.
- Có thể tự giải thích vì sao bản sửa trong `Observer` là cần thiết.

## Mức độ
Thông hiểu
