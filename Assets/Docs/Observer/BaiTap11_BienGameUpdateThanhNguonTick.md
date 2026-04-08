# Bài tập 11: Biến `GameUpdate` thành nguồn tick cho `Observer`

## Mục tiêu
- Kết hợp [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs) với `Observer`.
- Dùng event để phân phối thời gian thay vì để mỗi hệ thống tự hỏi giờ hiện tại.

## Tệp liên quan
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Bối cảnh
Nhiều hệ thống cùng cần biết thời gian trôi qua, ví dụ countdown, daily reward, auto save, monitor. Nếu mỗi nơi tự quản lý timer riêng thì code sẽ phân tán.

## Yêu cầu
Thiết kế một cơ chế sao cho:
- `GameUpdate` là nơi tạo nhịp
- mỗi giây phát `Observer.Instance.Notify("TIME_TICK", currentTime)`
- một listener nhận `TIME_TICK` và log ra console mỗi 5 giây

Nếu làm thêm được:
- tránh bắn event lặp lại nhiều lần trong cùng một giây
- nêu rõ listener nên subscribe và unsubscribe ở đâu

## Gợi ý
- Có thể dùng `GameUpdate.Current` để biết thời gian hiện tại.
- Chỉ phát event khi giá trị giây thực sự thay đổi.
- `GameUpdate` và `Observer` ở đây không cạnh tranh nhau, mà bổ trợ nhau.

## Câu hỏi mở
- Nếu phát `TIME_TICK` mỗi frame thay vì mỗi giây, hệ thống nào sẽ bị ảnh hưởng đầu tiên.
- Tại sao không cho tất cả nơi cần thời gian đăng ký trực tiếp vào `GameUpdate.AddTask`?

## Kết quả mong đợi
- `GameUpdate` đóng vai trò nguồn thời gian.
- `Observer` đóng vai trò phân phối sự kiện cho nhiều listener độc lập.

## Mức độ
Vận dụng
