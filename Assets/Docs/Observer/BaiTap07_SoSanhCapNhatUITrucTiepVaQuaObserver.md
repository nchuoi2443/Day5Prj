# Bài tập 07: So sánh cập nhật UI trực tiếp và qua `Observer`

## Mục tiêu
- Hiểu lợi ích của giảm coupling giữa data và UI.
- Nhìn ra khi nào Observer giúp code dễ mở rộng hơn cách gọi trực tiếp.

## Tệp liên quan
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)

## Bối cảnh
Khi `playerCash` đổi, bạn có thể:
- gọi trực tiếp vào `CashUI`
- hoặc chỉ phát `Observer.Instance.Notify("PLAYER_CASH_CHANGED", value)`

Trong một project nhỏ, hai cách đều chạy được. Vấn đề nằm ở khả năng mở rộng sau này.

## Yêu cầu
So sánh hai cách tiếp cận theo các tiêu chí:
- độ phụ thuộc giữa các class
- khả năng thêm UI mới
- khả năng test độc lập
- nguy cơ quên cập nhật một nơi
- độ rõ ràng khi debug

Sau đó kết luận:
- Trường hợp nào nên gọi trực tiếp.
- Trường hợp nào nên dùng `Observer`.

## Gợi ý
- Hãy tưởng tượng ngoài `CashUI` còn có `TopBarUI`, `ShopPanel`, `RewardPopup`.
- Gọi trực tiếp thường ổn khi quan hệ một-một và rất đơn giản.
- `Observer` phù hợp hơn khi một thay đổi cần phát ra nhiều nơi.

## Câu hỏi mở
- Nếu chỉ có đúng một listener duy nhất trong toàn project, dùng `Observer` có đáng không.
- Nếu dùng `Observer`, làm sao để tránh tình trạng topic bị rải rác khắp nơi.

## Kết quả mong đợi
- Giải thích được vì sao event-driven code giảm sự phụ thuộc cứng.
- Biết dùng `Observer` có chọn lọc thay vì lạm dụng.

## Mức độ
Thông hiểu
