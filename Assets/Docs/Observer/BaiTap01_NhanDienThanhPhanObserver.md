# Bài tập 01: Nhận diện thành phần của `Observer`

## Mục tiêu
- Nhận biết vai trò của class [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs).
- Xác định đúng các thành phần chính trong một hệ Observer đơn giản.

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Bối cảnh
Team đang muốn dùng `Observer` để tách gameplay, data và UI. Trước khi code thêm tính năng, bạn cần đọc class hiện có và giải thích được từng phần đang làm gì.

## Yêu cầu
Đọc [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs) và mô tả chức năng của các thành phần sau:
- `CallBackObserver`
- `dictObserver`
- `AddObserver`
- `RemoveObserver`
- `Notify(string topicName, object data)`
- `Notify(string topicName)`

Sau đó trả lời 3 câu hỏi:
- Trong mô hình này, ai là nơi phát sự kiện.
- Ai là nơi đăng ký lắng nghe.
- `topicName` đóng vai trò gì trong việc tổ chức event.

## Gợi ý
- Hãy đọc kỹ kiểu dữ liệu `Dictionary<string, HashSet<CallBackObserver>>`.
- Một `topicName` tương ứng với một nhóm callback đang nghe cùng một loại thay đổi.
- `HashSet` được dùng để tránh đăng ký trùng một callback nhiều lần.

## Câu hỏi mở
- Nếu không có `topicName`, class này sẽ gặp hạn chế gì.
- Vì sao `Observer` không nên chứa trực tiếp logic gameplay như cộng tiền hoặc spawn object.

## Kết quả mong đợi
- Phân biệt được nơi đăng ký, nơi hủy đăng ký và nơi phát event.
- Hiểu `Observer` chỉ là lớp trung gian chuyển tiếp sự kiện.

## Mức độ
Nhận biết
