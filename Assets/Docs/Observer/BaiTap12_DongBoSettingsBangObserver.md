# Bài tập 12: Đồng bộ settings bằng `Observer`

## Mục tiêu
- Kết hợp `UserData` với nhiều UI settings.
- Vận dụng `Observer` để đồng bộ trạng thái `soundOn`, `musicOn`, `vibrateOn`.

## Tệp liên quan
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Bối cảnh
Game có thể có nhiều panel settings, một popup pause, một popup main menu, và cả một icon âm thanh ở top bar. Khi người chơi đổi một toggle, các nơi khác cần phản ứng ngay.

## Yêu cầu
Thiết kế flow cho ba trạng thái:
- `soundOn`
- `musicOn`
- `vibrateOn`

Mỗi lần người chơi đổi một toggle:
- cập nhật giá trị trong `UserData`
- phát event phù hợp
- các panel khác tự refresh thông qua observer

Nếu làm thêm được:
- thêm một listener cho hệ audio để bật tắt âm thanh nền
- chỉ save data khi giá trị thực sự thay đổi

## Gợi ý
- Mỗi setting nên có topic riêng hoặc một topic chung với payload rõ ràng.
- Dữ liệu gửi qua event có thể là `bool`.
- Nên gom phần đổi dữ liệu vào một manager trung tâm để tránh sửa `UserData` lung tung.

## Câu hỏi mở
- Một topic riêng cho từng setting tốt hơn hay một topic chung như `SETTING_CHANGED` tốt hơn.
- Nếu hai panel cùng mở và cùng đổi setting gần như đồng thời, hệ thống cần cẩn thận gì.

## Kết quả mong đợi
- Không panel nào gọi trực tiếp panel khác.
- Thay đổi settings ở một nơi sẽ đồng bộ tới các nơi khác qua event.

## Mức độ
Vận dụng
