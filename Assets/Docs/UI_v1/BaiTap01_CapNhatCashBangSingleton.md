# Bài tập 01: Cập nhật `CashText` bằng `Singleton`

## Mục tiêu
- Hiểu cách cập nhật UI trực tiếp khi dữ liệu tiền thay đổi mà không cần `Observer`.
- Nhìn ra điểm coupling khi `UI` gọi thẳng vào manager hoặc nơi giữ dữ liệu.

## Tệp liên quan
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`Singleton.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Singleton.cs)

## Bối cảnh
Bạn có một `CashText` trên HUD. Khi người chơi nhận coin, bạn muốn cập nhật text ngay bằng cách gọi trực tiếp một `UIManager.Instance` hoặc một manager giữ `UserData`, không đi qua `Observer`.

## Yêu cầu
Mô tả một flow đơn giản gồm các bước sau:
- nơi cộng `playerCash`
- nơi gọi `Save()`
- nơi gọi cập nhật `CashText`
- dữ liệu nào cần truyền trực tiếp sang UI

Viết thêm pseudo-code ngắn cho tình huống:
- `CoinController` gọi hàm cộng tiền
- manager cập nhật `UserData.playerCash`
- manager gọi `HUDView.Instance.SetCash(...)`

## Gợi ý
- `UserData` đang giữ `playerCash`, nên logic đổi tiền nên gom về một chỗ.
- Nếu nhiều nơi cùng tự sửa `playerCash`, UI rất dễ bị quên cập nhật.
- Với cách làm này, caller thường phải biết đích danh class UI cần gọi.

## Câu hỏi mở
- Nếu scene chưa có `HUDView`, lời gọi `HUDView.Instance.SetCash(...)` cần xử lý null hay tự tạo object.
- Nếu sau này có thêm `ShopPopup` cũng cần hiện tiền, bạn sẽ gọi cập nhật ở mấy nơi.

## Kết quả mong đợi
- Vẽ được luồng cập nhật UI trực tiếp không cần event.
- Thấy rõ ưu điểm là dễ hiểu, nhưng đổi lại là coupling cao hơn.

## Mức độ
Nhận biết
