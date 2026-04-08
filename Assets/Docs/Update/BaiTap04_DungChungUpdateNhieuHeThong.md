# Bài tập 04: Dùng chung Update cho nhiều hệ thống

## Mục tiêu
- Hiểu cách nhiều tính năng có thể dùng chung `Game.Update`.
- Luyện với danh sách `tasks` để quản lý nhiều callback cùng lúc.

## Tình huống
Giả sử game có 3 hệ thống:
- Countdown UI
- Auto save
- Nhân vật nhấp nháy màu

Cả 3 hệ thống đều đăng ký task vào cùng `Game.Update`.

## Yêu cầu
Tạo 3 hàm test riêng:
- `UpdateCountdown()`
- `UpdateAutoSave()`
- `UpdateBlinkColor()`

Đăng ký cả 3 vào `Game.Update`.

Sau đó:
- Sau 5 giây, hủy `UpdateBlinkColor`
- Giữ lại 2 task còn lại

## Gợi ý
- Bạn có thể kết hợp với `Game.Update.Current` để đếm thời gian.
- Mỗi hàm nên log một nội dung khác nhau để dễ nhận biết.
- Mục tiêu bài này là thấy một `Update` trung tâm phục vụ nhiều nội dung.

## Câu hỏi
- Lợi ích của việc dùng chung `Game.Update` là gì?
- Khi nào nên tách thành hệ thống riêng thay vì dồn hết vào một nơi?

## Kết quả mong đợi
- Hiểu cách một delegate `onUpdate` có thể chứa nhiều hàm.
- Hiểu cách bổ sung và rút bớt task theo vòng đời tính năng.

## Mức độ
Trung bình khá
