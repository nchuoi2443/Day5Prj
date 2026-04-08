# Bài tập 05: Dữ liệu lồng nhau trong ShopCatalog

## Mục tiêu
- Phân tích cấu trúc dữ liệu nhiều tầng trong shop.
- Hiểu cách một `ScriptableObject` lớn được chia thành category, pack và reward.

## Cấu trúc dữ liệu liên quan
- `ShopCatalog`
- `ShopCategoryData`
- `ShopPackData`
- `RewardPayload`
- `RewardEntry`
- `enum ShopCategory`, `ShopCurrency`, `RewardType`, `PurchaseLimit`

## Yêu cầu
Viết một hàm tổng hợp thông tin shop để hiển thị trên UI hoặc debug.

Hàm cần:
- Duyệt qua từng category
- Duyệt qua từng pack trong category
- Duyệt qua từng reward trong pack
- Tạo ra chuỗi mô tả dễ đọc, ví dụ:
  `Coins -> 100 Coins -> Coin x100`

## Gợi ý
- Dùng nhiều vòng lặp lồng nhau.
- Tách logic thành các hàm nhỏ:
  `DescribeCategory`
  `DescribePack`
  `DescribeReward`
- Chú ý một pack có thể mua bằng coin, diamond hoặc IAP.

## Thách thức nâng cao
Làm thêm 2 bài toán:
- Tính tổng số lượng reward `Coin` của tất cả pack trong shop
- Tìm pack có `discountPercent` cao nhất

## Kết quả mong đợi
- Người học đọc và xử lý được cấu trúc dữ liệu lồng nhau nhiều cấp.
- Hiểu cách thiết kế data cho shop trong game mobile.

## Mức độ
Khó
