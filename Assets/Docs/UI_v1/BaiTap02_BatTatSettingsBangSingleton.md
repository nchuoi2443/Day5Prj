# Bài tập 02: Bật tắt settings bằng `Singleton`

## Mục tiêu
- Luyện cách đồng bộ UI settings bằng lời gọi trực tiếp.
- So sánh sự tiện lợi và rủi ro của cách `Toggle -> Manager -> Save`.

## Tệp liên quan
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`Singleton.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Singleton.cs)

## Bối cảnh
Menu settings có 3 toggle:
- sound
- music
- vibrate

Bạn muốn mỗi toggle khi đổi trạng thái sẽ gọi trực tiếp `SettingsManager.Instance.SetSound(bool)` hoặc các hàm tương tự, rồi cập nhật lại icon trên UI ngay tại chỗ.

## Yêu cầu
Thiết kế một cách làm không dùng `Observer` cho 3 nhóm trạng thái trên. Với mỗi nhóm, hãy nêu:
- hàm public mà UI sẽ gọi
- biến nào trong `UserData` bị thay đổi
- khi nào cần `Save()`
- UI nào cần refresh lại ngay

Sau đó trả lời:
- Có nên cho mỗi `Toggle` tự ghi thẳng vào `UserData` không.
- Vì sao nên gom logic vào một manager trung gian.

## Gợi ý
- `UserData` đã có `soundOn`, `musicOn`, `vibrateOn`.
- Nếu mỗi toggle tự save riêng, code sẽ dễ lặp.
- Nếu nhiều màn hình cùng chỉnh settings, bạn cần một nơi làm chuẩn.

## Câu hỏi mở
- Nếu `SettingsPopup` đóng rồi mở lại, dữ liệu hiển thị nên đọc từ đâu.
- Nếu có thêm nút bật tắt sound ngoài HUD, bạn sẽ tránh việc 2 chỗ hiển thị lệch nhau như thế nào.

## Kết quả mong đợi
- Thiết kế được flow `UI -> Singleton Manager -> UserData -> UI`.
- Biết lý do nên gom logic settings vào một đầu mối.

## Mức độ
Thông hiểu
