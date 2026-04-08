# Bài tập 17: Hệ thống cảnh báo listener bị quên hủy

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Đề bài
Thiết kế một cách để phát hiện các listener đăng ký vào `Observer` nhưng không được hủy đúng vòng đời.

Yêu cầu:
- mô tả một cơ chế kiểm tra hoặc debug để phát hiện callback bị giữ lại ngoài ý muốn
- nêu ra cách tái hiện lỗi bằng một `MonoBehaviour` bật tắt nhiều lần
- giải thích hậu quả có thể xảy ra với UI hoặc gameplay nếu callback cũ vẫn còn tồn tại
- đề xuất tiêu chí để xác định đâu là false positive và đâu là lỗi thật

## Mức độ
Vận dụng cao
