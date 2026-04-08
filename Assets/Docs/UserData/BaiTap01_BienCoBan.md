# Bài tập 01: Quản lý biến cơ bản trong UserData

## Mục tiêu
- Làm quen với dữ liệu kiểu `int` và `bool` trong [`UserData`](/Users/h97/Documents/github/trainning_unity/Assets/Data/UserData.cs).
- Hiểu cách game lưu các trạng thái cơ bản của người chơi.

## Cấu trúc dữ liệu liên quan
- `int playerCash`
- `bool soundOn`
- `bool musicOn`
- `bool vibrateOn`

## Yêu cầu
Tạo thêm 2 trường mới trong `UserData`:
- `int playerDiamond`
- `bool tutorialCompleted`

Sau đó:
- Gán giá trị mặc định hợp lý trong constructor.
- In ra Console toàn bộ thông tin của người chơi khi game bắt đầu.

## Gợi ý
- `playerDiamond` có thể bắt đầu từ `0`.
- `tutorialCompleted` có thể bắt đầu từ `false`.
- Bạn có thể sửa [`GameManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/GameManager.cs) để log từng giá trị thay vì log cả object.

## Kết quả mong đợi
- `UserData` chứa thêm dữ liệu mới.
- Khi Play trong Unity, Console hiện được cash, diamond và các trạng thái on/off.

## Mức độ
Dễ
