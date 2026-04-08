# Bài tập 02: Trả object về pool bằng `SetActive(false)`

## Mục tiêu
- Hiểu vai trò của `ReturnToMyPool.OnDisable()` trong [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs).
- Quan sát cách object tự quay về pool khi bị tắt.

## Đoạn code liên quan
```csharp
public void OnDisable()
{
    pool.AddToPool(gameObject);
}
```

## Yêu cầu
Mở rộng bài trước:
- Sau khi lấy object từ pool, cho object tự `SetActive(false)` sau 2 giây
- Có thể dùng `Coroutine`, `Invoke`, hoặc một script nhỏ như `AutoDisable`

Kết quả:
- Nhấn `Space` để spawn object
- Sau 2 giây object biến mất
- Nhấn `Space` lần tiếp theo, object cũ được dùng lại thay vì tạo mới mãi

## Gợi ý
- Gắn script `AutoDisable` lên prefab để code gọn hơn.
- Dùng `GetInstanceID()` để kiểm tra object có thực sự được tái sử dụng hay không.

## Câu hỏi
- Vì sao chỉ cần `SetActive(false)` là object quay về pool?
- Nếu object bị `Destroy(gameObject)` thì `stack` trong pool sẽ xử lý thế nào ở lần `Get()` sau?

## Mức độ
Dễ
