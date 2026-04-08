# Bài tập 08: Phân tích bug khi trả object về pool bằng `OnDisable`

## Mục tiêu
- Phân tích rủi ro thiết kế hiện tại của [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs).
- Hiểu vì sao `OnDisable()` không phải lúc nào cũng đồng nghĩa với "trả object về pool an toàn".

## Tình huống
Hiện tại object pooled được trả về pool bằng:
```csharp
public void OnDisable()
{
    pool.AddToPool(gameObject);
}
```

Hãy dựng tình huống sau:
- Có một `ParentSpawner`
- Các object spawn ra được gắn làm con của parent này
- Khi tắt `ParentSpawner`, toàn bộ child bị `OnDisable()`

## Yêu cầu
Phân tích và trả lời 4 ý:
- Vì sao các child bị thêm vào pool dù người chơi không chủ động "release" chúng
- Bug gì có thể xảy ra khi bật lại parent hoặc spawn tiếp object mới
- Vì sao cùng một instance có thể bị dùng lặp lại sai trạng thái
- Đề xuất một API an toàn hơn, ví dụ `Release(GameObject obj)` thay vì phụ thuộc hoàn toàn vào `OnDisable()`

## Gợi ý
- Tách khái niệm "object bị disable" và "object được trả về pool".
- Nghĩ thêm về trường hợp unload scene hoặc object bị disable do logic khác.

## Kết quả mong đợi
- Người học nhìn ra vấn đề thiết kế thay vì chỉ nhìn thấy code chạy được.
- Có định hướng để refactor `PoolManager` ở bài sau.

## Mức độ
Khó
