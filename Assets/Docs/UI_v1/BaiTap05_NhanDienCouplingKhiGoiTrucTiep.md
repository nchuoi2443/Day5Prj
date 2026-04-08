# Bài tập 05: Nhận diện coupling khi UI gọi trực tiếp qua `Singleton`

## Mục tiêu
- Nhìn ra mặt trái của cách tương tác trực tiếp giữa gameplay và UI.
- Biết tự đánh giá khi nào cách `Singleton` là đủ, khi nào cần tách thêm lớp trung gian.

## Tệp liên quan
- [`Singleton.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Singleton.cs)
- [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs)
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)

## Bối cảnh
Bạn đang làm nhanh một prototype. Gameplay code có thể gọi trực tiếp:
- `HUDView.Instance.SetCash(...)`
- `SettingsPopup.Instance.Refresh()`
- `PoolManager.Instance.Get(...)`

Cách này chạy nhanh và dễ đọc, nhưng khi số màn hình tăng lên thì quan hệ phụ thuộc giữa các class cũng tăng theo.

## Yêu cầu
Phân tích 3 rủi ro khi dùng lời gọi trực tiếp qua `Singleton` cho UI:
- một object chưa tồn tại trong scene
- một thay đổi dữ liệu cần cập nhật nhiều màn hình
- logic gameplay biết quá nhiều về class UI cụ thể

Với mỗi rủi ro, hãy nêu:
- ví dụ thực tế có thể xảy ra
- hậu quả dễ gặp
- cách giảm coupling nhưng vẫn chưa cần dùng `Observer`

## Gợi ý
- Có thể gom nhiều lời gọi UI vào một `UIManager.Instance`.
- Có thể để popup tự `Refresh()` trong `OnEnable()` bằng cách đọc dữ liệu hiện tại.
- Không phải bài toán nào cũng cần event bus; đôi khi chỉ cần tách rõ đầu mối gọi.

## Câu hỏi mở
- Trong prototype ngắn hạn, coupling ở mức nào là chấp nhận được.
- Nếu team có thêm 3 màn hình mới cùng dùng `playerCash`, dấu hiệu nào cho thấy nên refactor tiếp.

## Kết quả mong đợi
- Đánh giá được cái giá phải trả của cách gọi trực tiếp.
- Biết chọn giải pháp đơn giản trước, nhưng không mù mờ về giới hạn của nó.

## Mức độ
Vận dụng
