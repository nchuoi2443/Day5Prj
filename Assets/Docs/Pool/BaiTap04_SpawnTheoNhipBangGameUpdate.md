# Bài tập 04: Spawn theo nhịp bằng `Game.Update`

## Mục tiêu
- Kết hợp `PoolManager` với [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs).
- Hiểu cách dùng một `Update` trung tâm để điều khiển nhịp spawn.

## Đoạn code liên quan
```csharp
public void AddTask(Action task)
{
    if (tasks.Contains(task)) return;
    onUpdate += task;
    tasks.Add(task);
}
```

## Yêu cầu
Tạo script `PoolSpawnerByUpdate`:
- Có `public GameObject prefab`
- Có biến `float spawnInterval = 0.5f`
- Có hàm `TickSpawn()`

Trong `OnEnable()`:
- Đăng ký `TickSpawn` vào `Game.Update.AddTask(...)`

Trong `OnDisable()`:
- Hủy bằng `Game.Update.RemoveTask(...)`

Trong `TickSpawn()`:
- Tự tích lũy thời gian
- Cứ đủ `spawnInterval` thì lấy một object từ pool để spawn

## Gợi ý
- Không nên spawn mỗi frame.
- Có thể dùng `Time.deltaTime` để cộng dồn thời gian.

## Câu hỏi
- Vì sao phải `RemoveTask` trong `OnDisable()`?
- Nếu gọi `AddTask(TickSpawn)` nhiều lần thì `GameUpdate` hiện tại xử lý ra sao?

## Mức độ
Trung bình
