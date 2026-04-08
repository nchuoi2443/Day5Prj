# Bài tập 03: Spawn object tại nhiều vị trí khác nhau

## Mục tiêu
- Dùng overload `Get(GameObject obj, Vector3 position)` trong [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs).
- Thực hành spawn object từ pool ở nhiều vị trí ngẫu nhiên.

## Đoạn code liên quan
```csharp
public GameObject Get(GameObject obj, Vector3 position)
{
    tmp = Get(obj);
    tmp.transform.position = position;
    return tmp;
}
```

## Yêu cầu
Tạo một script `PoolDemo03`:
- Có `public GameObject prefab`
- Có vùng spawn hình chữ nhật hoặc bán kính spawn

Khi nhấn `Space`:
- Lấy object từ pool
- Spawn tại một vị trí ngẫu nhiên trong vùng đã chọn

Kết quả:
- Nhiều object xuất hiện ở các vị trí khác nhau
- Khi object tự disable và spawn lại, chúng tiếp tục được tái sử dụng

## Gợi ý
- Có thể dùng `Random.Range` để tạo `Vector3`.
- Nên log cả vị trí spawn để dễ so sánh.

## Thách thức nâng cao
- Viết thêm hàm `SpawnAtMousePosition()` để spawn đúng vị trí click trong world.

## Mức độ
Dễ
