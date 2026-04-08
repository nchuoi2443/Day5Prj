# Bài tập 10: Xây hệ thống bullet hoàn chỉnh với Pool, Update và UserData

## Mục tiêu
- Tổng hợp kiến thức từ [`PoolManager.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Misc/PoolManager.cs), [`GameUpdate.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Core/GameUpdate.cs) và [`UserData.cs`](/Users/h97/Documents/github/trainning_unity/Assets/Script/Data/UserData.cs).
- Thiết kế một hệ thống gameplay nhỏ nhưng đủ vòng đời.

## Yêu cầu
Xây một hệ thống bắn đạn đơn giản:
- Enemy hoặc player bắn ra bullet từ pool theo nhịp bằng `Game.Update`
- Bullet tự bay thẳng và tự trả về pool sau một thời gian hoặc khi va chạm
- Không `Instantiate` và `Destroy` liên tục trong lúc chơi

Kết hợp với `UserData`:
- Thêm `int totalBulletSpawn`
- Thêm `int totalBulletHit`
- Thêm `int bestActiveBullet`

Trong quá trình chơi:
- Cập nhật các thống kê trên
- Lưu dữ liệu bằng `Game.Data.Save<UserData>()`
- In ra thông tin debug sau mỗi đợt bắn

## Ràng buộc thiết kế
- Khi object chứa spawner bị disable, phải hủy task đã đăng ký với `Game.Update`
- Không để bullet đang active bị đưa nhầm vào pool do các tình huống disable ngoài ý muốn
- Cần giới hạn số bullet active cùng lúc để tránh tràn scene

## Thách thức nâng cao
- Thêm `Prewarm` cho bullet trước khi bắt đầu màn chơi
- Thêm UI debug hiển thị:
  `Active Bullets / Total Spawn / Total Hit`

## Kết quả mong đợi
- Người học ghép được 3 hệ thống rời rạc thành một mini feature hoàn chỉnh.
- Phân biệt được phần nào là logic gameplay, phần nào là logic quản lý tài nguyên và phần nào là logic lưu dữ liệu.

## Mức độ
Khó
