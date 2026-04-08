# Bài tập 04: Phân biệt `Observer` và `GameUpdate`

## Mục tiêu
- Hiểu điểm giống và khác giữa callback theo topic và callback chạy theo vòng lặp `Update`.
- So sánh hai hệ thống có sẵn trong repo.

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)

## Bối cảnh
Trong project hiện có cả `Observer` và `GameUpdate`. Người mới thường thấy cả hai đều gọi callback và nghĩ rằng chúng thay thế cho nhau.

## Yêu cầu
Viết phần so sánh ngắn cho các cặp khái niệm sau:
- `AddObserver` và `AddTask`
- `Notify` và `Update`
- `topicName` và `tasks`
- callback theo event và callback theo frame

Sau đó trả lời:
- Khi nào nên dùng `Observer`.
- Khi nào nên dùng `GameUpdate`.
- Khi nào nên kết hợp cả hai.

## Gợi ý
- `Observer` là push theo sự kiện.
- `GameUpdate` là chạy lặp liên tục.
- Một hệ thống có thể dùng `GameUpdate` để tạo nhịp, rồi dùng `Observer` để phát sự kiện ra ngoài.

## Câu hỏi mở
- Nếu dùng `Observer` để thay toàn bộ `Update`, code sẽ gặp bất tiện gì.
- Nếu dùng `GameUpdate` để thay cho event dữ liệu, code sẽ bị coupling ở điểm nào.

## Kết quả mong đợi
- Hiểu hai hệ thống phục vụ hai loại bài toán khác nhau.
- Biết chọn đúng công cụ trước khi code.

## Mức độ
Thông hiểu
