# Bài tập 09: `CashTextView` lắng nghe `Observer`

## Mục tiêu
- Vận dụng vòng đời `OnEnable` và `OnDisable` khi đăng ký event.
- Dùng `Observer` để cập nhật UI coin.

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)

## Bối cảnh
Bạn cần một script UI hiển thị tiền. Script này không nên biết nơi nào đang cộng tiền, chỉ nên biết khi nào `playerCash` thay đổi.

## Yêu cầu
Tạo script `CashTextView` với các yêu cầu:
- đăng ký nghe `PLAYER_CASH_CHANGED` trong `OnEnable`
- hủy đăng ký trong `OnDisable`
- callback nhận `object data` và ép kiểu về `int`
- cập nhật `TMP_Text` hoặc `Debug.Log`

Nếu làm thêm được, hãy bổ sung:
- cập nhật giá trị ban đầu khi UI vừa bật
- kiểm tra kiểu dữ liệu nhận được trước khi ép kiểu

## Gợi ý
- Tạo một method riêng như `OnCashChanged(object data)` để tiện unsubscribe.
- Tránh dùng lambda ẩn danh nếu sau đó bạn còn cần `RemoveObserver`.
- Nếu UI có thể bật tắt nhiều lần, hãy kiểm tra logic đăng ký thật kỹ.

## Câu hỏi mở
- Nếu `CashTextView` quên `RemoveObserver` trong `OnDisable`, lỗi có thể biểu hiện thế nào.
- Có nên cho callback lấy `UserData` trực tiếp thay vì nhận `int` từ event không.

## Kết quả mong đợi
- UI tự cập nhật khi cash thay đổi.
- Không bị đăng ký trùng callback khi panel bật tắt nhiều lần.

## Mức độ
Vận dụng
