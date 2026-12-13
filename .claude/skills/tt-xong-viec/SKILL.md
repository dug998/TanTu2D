---
name: tt-xong-viec
description: Đóng một việc đúng chuẩn studio: test, chạy server + 2 client, quay clip, cập nhật TIEN_DO, TU_QUYET, CHANGELOG, commit. Dùng khi xong mỗi bước trong NHIEM_VU_LOP1 / NHIEM_VU_LOP2.
---
# Xong một việc

1. Test đơn vị cho công thức mới; test chấp nhận theo cột "Xong khi" của `NHIEM_VU_LOP*.md`.
2. Checklist trải nghiệm `CAM_GIAC_LOP*.md` các dòng liên quan.
3. Chạy `Game.Server` + 2 client trên 1 máy, làm đúng việc vừa xong.
4. Quay 10–20 giây (`docs/video/<ngay>_<buoc>.mp4`) hoặc chụp ảnh.
5. `tt-kiem-du-lieu` nếu có đổi dữ liệu.
6. Cập nhật `docs/TIEN_DO.md` theo `GOI_LOP1/MAU_TIEN_DO.md`; quyết định tự chọn ghi `docs/TU_QUYET.md`; ghi `docs/CHANGELOG.md`.
7. Commit 1 việc / 1 commit, thông điệp: `<bước>: <việc>`; game luôn mở được.
