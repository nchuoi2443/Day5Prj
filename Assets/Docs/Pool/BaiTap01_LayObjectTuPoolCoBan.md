# Bài tập 01: Lấy object từ PoolManager

## Mục tiêu
- Làm quen với hàm `Get(GameObject obj)` trong [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs).
- Hiểu cách pool tái sử dụng object thay vì `Instantiate` liên tục.

## Đoạn code liên quan
```csharp
public GameObject Get(GameObject obj)
{
    if (dicPools.ContainsKey(obj) == false)
    {
        dicPools.Add(obj, new MyPool(obj));
    }
    return dicPools[obj].Get();
}
```

## Yêu cầu
Tạo một script test, ví dụ `PoolDemo01`, có:
- Một `public GameObject prefab`
- Một hàm `Spawn()`

Trong `Update()`:
- Khi nhấn phím `Space`, gọi `PoolManager.Instance.Get(prefab)`

Kết quả:
- Mỗi lần nhấn `Space`, scene xuất hiện một object mới hoặc object được lấy lại từ pool.

## Gợi ý
- Gắn `PoolManager` vào một object trong scene trước khi test.
- Dùng `Debug.Log` để in ra tên object vừa lấy được.

## Câu hỏi
- Lần đầu gọi `Get(prefab)` thì điều gì xảy ra trong `MyPool.Get()`?
- Vì sao pooling thường rẻ hơn `Instantiate` liên tục?

## Mức độ
Dễ
