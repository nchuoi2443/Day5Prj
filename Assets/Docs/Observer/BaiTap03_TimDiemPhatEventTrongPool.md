# Bài tập 03: Tìm điểm phát event trong `PoolManager`

## Mục tiêu
- Nhận biết vị trí hợp lý để phát event trong [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs).
- Hiểu mối liên hệ giữa vòng đời object và `Observer`.

## Tệp liên quan
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Bối cảnh
Bạn muốn làm một màn hình monitor đếm số object đang hoạt động trong pool, nhưng không muốn viết logic UI trực tiếp vào `PoolManager`.

## Yêu cầu
Đọc [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs) và xác định:
- Nên phát event ở đâu khi object được lấy ra từ pool.
- Nên phát event ở đâu khi object được trả về pool.
- Nên đặt `topicName` nào cho hai sự kiện này.
- Dữ liệu nên gửi kèm qua event là gì.

## Gợi ý
- Tập trung vào `MyPool.Get()` và `AddToPool(GameObject obj)`.
- Listener có thể chỉ cần biết `GameObject`, nhưng cũng có thể cần thêm thời điểm hoặc tên prefab.

## Câu hỏi mở
- Có nên phát event trong `ReturnToMyPool.OnDisable()` không, hay chỉ nên phát ở `AddToPool`?
- Nếu object bị destroy hẳn thay vì trả về pool, monitor có thể sai ở điểm nào?

## Kết quả mong đợi
- Xác định được ít nhất 2 điểm phát event trong vòng đời pool.
- Hiểu `Observer` giúp tách thống kê và UI ra khỏi hệ thống pooling.

## Mức độ
Nhận biết
