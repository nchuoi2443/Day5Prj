# Bài tập 09: Nâng cấp `PoolManager` để dùng an toàn hơn

## Mục tiêu
- Refactor [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs) sau khi đã phân tích rủi ro ở bài trước.
- Thiết kế API rõ ràng hơn cho lấy, trả và khởi tạo sẵn object.

## Yêu cầu
Sửa `PoolManager` theo 3 hướng:
- Thêm `Release(GameObject obj)` để trả object về pool một cách tường minh
- Thêm `Prewarm(GameObject prefab, int count)` để tạo sẵn object trong pool
- Chỉnh logic spawn tại vị trí để set position trước khi object bắt đầu chạy logic gameplay

## Gợi ý
- `Release` có thể `SetActive(false)` rồi đưa vào stack theo cách có kiểm soát.
- `Prewarm` nên tạo trước `count` object, gắn thông tin pool và đẩy vào stack.
- Xem lại vấn đề hiện tại: `Get(obj, position)` đang bật object rồi mới set vị trí.

## Câu hỏi
- Nếu chuyển sang `Release`, `ReturnToMyPool` còn cần giữ vai trò gì?
- `Prewarm` giúp gì cho các hiệu ứng hoặc bullet spawn liên tục?

## Kết quả mong đợi
- API pool rõ nghĩa hơn.
- Giảm rủi ro object bị thêm nhầm vào pool.

## Mức độ
Khó
