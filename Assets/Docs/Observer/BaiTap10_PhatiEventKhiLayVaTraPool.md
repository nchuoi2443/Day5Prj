# Bài tập 10: Phát event khi lấy và trả object trong pool

## Mục tiêu
- Kết hợp [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs) với `Observer`.
- Biến hệ thống pool thành nơi phát event cho monitor hoặc UI khác.

## Tệp liên quan
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Bối cảnh
Bạn muốn biết khi nào object được lấy ra hoặc được trả về pool mà không nhét thêm logic thống kê vào chính `PoolManager`.

## Yêu cầu
Sửa hoặc thiết kế lại flow để phát hai event:
- `POOL_OBJECT_GET`
- `POOL_OBJECT_RETURNED`

Yêu cầu thêm:
- dữ liệu gửi kèm là `GameObject`
- listener có thể dùng event để log tên object hoặc đếm số object active
- không làm `PoolManager` phụ thuộc vào class UI cụ thể nào

## Gợi ý
- `POOL_OBJECT_GET` phù hợp nhất trong `MyPool.Get()`.
- `POOL_OBJECT_RETURNED` phù hợp nhất trong `AddToPool(GameObject obj)`.
- Hãy cân nhắc kỹ chuyện `OnDisable` đang gọi `AddToPool`, vì đây là một flow khá nhạy cảm trong pooling.

## Câu hỏi mở
- Nếu một object bị `SetActive(false)` vì lý do khác, event trả pool có thể bị bắn sai không.
- Có cần truyền thêm prefab gốc hoặc thời điểm spawn để monitor thống kê tốt hơn không.

## Kết quả mong đợi
- Pool trở thành nguồn phát event chung cho hệ thống khác.
- UI monitor hoặc analytics có thể gắn vào sau mà không sửa pool thêm lần nữa.

## Mức độ
Vận dụng
