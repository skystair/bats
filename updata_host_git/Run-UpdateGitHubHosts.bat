@echo off
chcp 65001 >nul 2>&1
echo ============================================
echo       GitHub Hosts 更新工具
echo ============================================
echo.

:: 检查管理员权限
fltmc >nul 2>&1
if %errorLevel% neq 0 (
    echo [提示] 需要管理员权限，正在请求提升...
    powershell -Command "Start-Process -Verb RunAs -FilePath '%~f0'"
    exit /b
)

echo [信息] 已获取管理员权限，开始执行脚本...
echo.

:: 运行 PowerShell 脚本
powershell -ExecutionPolicy Bypass -NoProfile -File "%~dp0Update-GitHubHosts.ps1"

echo.
echo ============================================
echo 脚本执行完毕
echo ============================================
pause