@echo off
chcp 65001 >nul
REM =====================================================================
REM  Đẩy đồ án lên GitHub: https://github.com/phuongg-2410/ASPNET-vx24tt80161-nguyenhongtuyetphuong-QLTV
REM  Trước khi chạy:
REM   1. Cài Git: https://git-scm.com/download/win
REM   2. Tạo repository RỖNG tên ASPNET-vx24tt80161-nguyenhongtuyetphuong-QLTV trên GitHub
REM      (không tick "Add a README file")
REM   3. Nhấp đúp file này. Lần đầu Git sẽ mở cửa sổ đăng nhập GitHub.
REM =====================================================================
cd /d "%~dp0"

git --version >nul 2>&1 || (echo [LOI] Chua cai Git. & pause & exit /b 1)

git config user.name >nul 2>&1 || git config --global user.name "Nguyen Hong Tuyet Phuong"
git config user.email >nul 2>&1 || (
  set /p EMAIL=Nhap email tai khoan GitHub cua ban: 
  call git config --global user.email "%%EMAIL%%"
)

if not exist ".git" (
  git init
  git branch -M main
)

git remote get-url origin >nul 2>&1 || git remote add origin https://github.com/phuongg-2410/ASPNET-vx24tt80161-nguyenhongtuyetphuong-QLTV.git

git add -A
git commit -m "Do an Quan ly thu vien - ASP.NET Core MVC" || echo (Khong co thay doi moi de commit)
git push -u origin main

echo.
echo Xong! Mo https://github.com/phuongg-2410/ASPNET-vx24tt80161-nguyenhongtuyetphuong-QLTV de kiem tra.
pause
