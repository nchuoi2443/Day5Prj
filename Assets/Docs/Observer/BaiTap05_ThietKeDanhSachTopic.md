# Bài tập 05: Thiết kế danh sách topic cho game

## Mục tiêu
- Thông hiểu cách đặt tên topic rõ nghĩa và có thể mở rộng.
- Tổ chức event xoay quanh `UserData`, `PoolManager` và `GameUpdate`.

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)

## Bối cảnh
Khi dự án bắt đầu có nhiều event hơn, việc đặt tên topic tùy hứng sẽ khiến code khó tìm và dễ bắn nhầm event.

## Yêu cầu
Thiết kế một bảng topic gồm tối thiểu 7 dòng, bao phủ các nhóm sau:
- thay đổi tiền người chơi
- bật tắt sound
- bật tắt music
- bật tắt vibrate
- lấy object từ pool
- trả object về pool
- tick thời gian

Với mỗi topic, hãy ghi rõ:
- tên topic
- kiểu dữ liệu truyền qua `object data`
- nơi phát event
- nơi lắng nghe event
- tình huống sử dụng điển hình

## Gợi ý
- Giữ cùng một quy tắc đặt tên, ví dụ toàn bộ viết hoa với dấu gạch dưới.
- Nếu một event không cần dữ liệu, vẫn phải nêu rõ lý do vì sao `Notify(topicName)` là đủ.

## Câu hỏi mở
- Nên đặt các topic này ở đâu để tránh gõ string rải rác nhiều nơi.
- Khi nào nên tách `PLAYER_CASH_CHANGED` thành nhiều event nhỏ hơn.

## Kết quả mong đợi
- Có một bảng topic đủ rõ để bắt đầu triển khai.
- Hiểu rằng quality của hệ Observer phụ thuộc nhiều vào cách thiết kế topic.

## Mức độ
Thông hiểu
