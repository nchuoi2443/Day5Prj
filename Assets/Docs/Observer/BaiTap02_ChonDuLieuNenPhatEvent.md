# Bài tập 02: Chọn dữ liệu nên phát event

## Mục tiêu
- Nhận biết dữ liệu nào trong [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs) phù hợp để đưa qua `Observer`.
- Tập suy nghĩ theo hướng dữ liệu thay đổi thì các nơi liên quan cùng phản ứng.

## Tệp liên quan
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Bối cảnh
Game có dữ liệu người chơi như tiền và trạng thái âm thanh. Nhiều màn hình UI có thể cần hiển thị hoặc phản ứng khi các giá trị này thay đổi.

## Yêu cầu
Xét các field trong [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs):
- `playerCash`
- `soundOn`
- `musicOn`
- `vibrateOn`

Với từng field, hãy trả lời:
- Có nên phát event khi giá trị thay đổi hay không.
- Nếu có, nên đặt `topicName` là gì.
- Dữ liệu nên truyền qua `object data` là gì.
- Có thể có những listener nào sẽ cần nghe event đó.

## Gợi ý
- Dữ liệu nào tác động tới UI hoặc nhiều hệ thống khác nhau thì rất phù hợp để phát event.
- `playerCash` thường liên quan tới top bar, shop, reward popup.
- `soundOn`, `musicOn`, `vibrateOn` thường liên quan tới settings panel và các hệ audio.

## Câu hỏi mở
- Có cần phát event nếu gán lại cùng một giá trị cũ không.
- Nếu một dữ liệu chỉ dùng trong đúng một chỗ duy nhất thì có nên dùng `Observer` không.

## Kết quả mong đợi
- Đề xuất được danh sách topic rõ nghĩa cho `UserData`.
- Bắt đầu hình dung mối liên hệ giữa data layer và UI qua event.

## Mức độ
Nhận biết
