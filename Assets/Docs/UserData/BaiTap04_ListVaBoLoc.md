# Bài tập 04: List và bộ lọc dữ liệu

## Mục tiêu
- Luyện thao tác với `List<T>` trong `DataAvatarCollection`, `DataFrameCollection`, `ShopCatalog`.
- Biết cách lọc danh sách theo điều kiện.

## Cấu trúc dữ liệu liên quan
- `List<DataAvatar> listAvatar`
- `List<DataFrame> listFrame`
- `List<ShopCategoryData> categories`
- `List<ShopPackData> packs`

## Yêu cầu
Viết 3 hàm lọc dữ liệu:
- Lấy tất cả avatar có `unlockType = Default`
- Lấy tất cả frame có `price > 0`
- Lấy tất cả pack shop đang `isSpecialOffer = true`

## Gợi ý
- Bạn có thể dùng vòng `for`, `foreach` hoặc LINQ nếu dự án cho phép.
- Nên trả về `List<T>` mới thay vì sửa trực tiếp danh sách gốc.
- Nghĩ về trường hợp danh sách null hoặc rỗng.

## Thách thức thêm
Tạo một hàm tổng quát hơn:
- Nhập vào `ShopCatalog`
- Trả về toàn bộ `ShopPackData` thuộc một `ShopCategory` cụ thể

## Kết quả mong đợi
- Có các hàm lọc dễ đọc, dễ test.
- Người học hiểu `List<T>` là cấu trúc dữ liệu dùng rất nhiều trong game để quản lý nội dung.

## Mức độ
Trung bình khá
