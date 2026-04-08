# Bài tập 18: Event chain giữa nhiều hệ thống

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)

## Đề bài
Thiết kế một chuỗi sự kiện gồm ít nhất 5 bước liên tiếp, bắt đầu từ `TIME_TICK` và kết thúc ở một thay đổi UI.

Ví dụ chuỗi có thể đi qua:
- timer hoàn thành
- mở reward
- cộng cash
- phát `PLAYER_CASH_CHANGED`
- cập nhật UI

Yêu cầu:
- liệt kê rõ từng bước trong chuỗi event
- chỉ ra nơi nào phát event và nơi nào nghe event ở mỗi bước
- phân tích rủi ro nếu một mắt xích trong chuỗi bị lỗi hoặc quên unsubscribe
- đề xuất cách debug khi chuỗi event dài và khó theo dõi

## Mức độ
Vận dụng cao
