# Bài tập 13: Daily reward dùng `TIME_TICK` và `UserData`

## Mục tiêu
- Vận dụng cao bằng cách kết hợp event thời gian và dữ liệu người chơi.
- Dùng `Observer` để tách controller phần thưởng khỏi UI và data consumer khác.

## Tệp liên quan
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)

## Bối cảnh
Bạn cần một `DailyRewardController` chỉ mở nhận thưởng khi đủ thời gian chờ. Khi người chơi claim, tiền tăng lên và UI cash phải tự cập nhật.

## Yêu cầu
Thiết kế controller có các chức năng:
- lắng nghe `TIME_TICK`
- xác định trạng thái `canClaim`
- khi người chơi claim thì cộng `playerCash`
- sau khi cộng tiền thì phát `PLAYER_CASH_CHANGED`
- UI reward chỉ cần biết trạng thái claimable, không được sửa tiền trực tiếp

Để dễ test, bạn có thể dùng mốc 60 giây thay cho 24 giờ.

## Gợi ý
- Lưu thời điểm nhận thưởng gần nhất.
- Mỗi lần nhận `TIME_TICK`, kiểm tra xem đã đủ thời gian chưa.
- Khi claim xong, reset lại mốc thời gian và phát event cần thiết.

## Câu hỏi mở
- `canClaim` nên được tính lại mỗi giây hay chỉ khi mở màn hình reward.
- Nếu game bị tắt giữa chừng, dữ liệu nào cần lưu để reward vẫn chính xác sau khi mở lại.

## Kết quả mong đợi
- Controller không cần tự cập nhật UI cash.
- Luồng thời gian, dữ liệu thưởng và UI được tách thành các trách nhiệm rõ ràng.

## Mức độ
Vận dụng cao
