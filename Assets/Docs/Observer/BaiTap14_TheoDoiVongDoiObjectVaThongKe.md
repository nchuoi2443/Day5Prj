# Bài tập 14: Theo dõi vòng đời object và thống kê

## Mục tiêu
- Vận dụng cao bằng cách ghép `PoolManager`, `GameUpdate` và `Observer`.
- Xây một monitor chỉ lắng nghe event, không can thiệp trực tiếp vào gameplay.

## Tệp liên quan
- [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs)
- [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs)
- [`Observer.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/Observer.cs)

## Bối cảnh
Team muốn xem object được spawn lúc nào, sống bao lâu, và có bao nhiêu object đang active mà không sửa quá nhiều vào các hệ gameplay chính.

## Yêu cầu
Tạo hoặc thiết kế `GameplayMonitor` lắng nghe các event:
- `POOL_OBJECT_GET`
- `POOL_OBJECT_RETURNED`
- `TIME_TICK`

Monitor cần tính và log ra:
- thời điểm spawn
- số object đang active
- tổng số object đã spawn
- thời gian sống của từng object trước khi quay về pool
- thời gian sống trung bình của object đã return

## Gợi ý
- Có thể lưu `Dictionary<GameObject, int>` để ghi nhận thời điểm spawn.
- `TIME_TICK` sẽ cung cấp mốc thời gian hiện tại để bạn tính duration.
- Đừng để monitor gọi ngược lại vào `PoolManager` để hỏi dữ liệu, hãy để event đẩy dữ liệu sang monitor.

## Câu hỏi mở
- Nếu object bị destroy thay vì return, monitor nên xử lý thế nào.
- Có nên dùng `Observer` hay để `PoolManager` gọi thẳng monitor trong bài toán này.

## Kết quả mong đợi
- Thống kê được tách khỏi logic pool.
- Monitor trở thành một listener độc lập có thể bật hoặc bỏ mà không ảnh hưởng gameplay.

## Mức độ
Vận dụng cao
