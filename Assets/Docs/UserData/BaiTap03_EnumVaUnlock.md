# Bài tập 03: Enum và logic unlock avatar frame

## Mục tiêu
- Hiểu vai trò của `enum` trong việc biểu diễn trạng thái và quy tắc.
- Áp dụng `UnlockType` cho avatar và frame.

## Cấu trúc dữ liệu liên quan
- `UnlockType`
- `DataAvatar`
- `DataFrame`

## Yêu cầu
Viết hàm kiểm tra một item đã mở khóa hay chưa.

Hàm cần xử lý các trường hợp:
- `Default`: luôn mở
- `Level`: mở khi người chơi đạt đủ `unlockLevel`
- `Purchase`: mở khi người chơi đã mua
- `LevelOrPurchase`: mở nếu đạt level hoặc đã mua

## Gợi ý
- Bạn có thể tạo một class helper mới, ví dụ `UnlockHelper`.
- Tạm thời có thể giả lập thông tin người chơi bằng các biến:
  `currentLevel`, `isPurchased`.
- Thử viết 2 overload: một cho `DataAvatar`, một cho `DataFrame`.

## Câu hỏi mở rộng
- Vì sao dùng `enum` dễ đọc và bảo trì hơn số nguyên magic number?
- Nếu sau này có thêm `AdsReward`, bạn sẽ mở rộng enum và logic như thế nào?

## Kết quả mong đợi
- Có một hàm trả về `bool` để xác định item có được sử dụng hay không.
- Người học biết cách dùng `enum` để điều khiển logic game.

## Mức độ
Trung bình
