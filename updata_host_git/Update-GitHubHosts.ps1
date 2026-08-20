# GitHub Hosts 更新脚本
# 功能：备份 hosts 文件，查询 GitHub 最新 IP，更新 hosts 文件
# 用法：以管理员身份运行此脚本
# 说明：通过公共 DNS 服务器查询，避免 DNS 污染

param(
    [string]$HostsPath = "$env:SystemRoot\System32\drivers\etc\hosts",
    [string]$BackupDir = "$env:USERPROFILE\Documents\hostbackup",
    [string[]]$GitHubDomains = @(
        "github.com",
        "gist.github.com",
        "raw.githubusercontent.com",
        "github.githubassets.com",
        "central.github.com",
        "desktop.githubusercontent.com",
        "assets-cdn.github.com",
        "avatars.githubusercontent.com",
        "avatars0.githubusercontent.com",
        "avatars1.githubusercontent.com",
        "avatars2.githubusercontent.com",
        "avatars3.githubusercontent.com",
        "avatars4.githubusercontent.com",
        "avatars5.githubusercontent.com",
        "api.github.com",
        "codeload.github.com"
    ),
    # 公共 DNS 服务器列表（用于绕过本地 DNS 污染）
    [string[]]$DNSServers = @(
        "8.8.8.8",        # Google DNS
        "8.8.4.4",        # Google DNS 备用
        "1.1.1.1",        # Cloudflare DNS
        "1.0.0.1",        # Cloudflare DNS 备用
        "208.67.222.222", # OpenDNS
        "185.222.222.222" # DNS.SB
    ),
    [switch]$Force
)

# ============================================================
# 检查管理员权限
# ============================================================
function Test-Admin {
    $currentUser = New-Object Security.Principal.WindowsPrincipal([Security.Principal.WindowsIdentity]::GetCurrent())
    return $currentUser.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
}

if (-not (Test-Admin)) {
    Write-Host "请以管理员身份运行此脚本。" -ForegroundColor Red
    Write-Host "右键点击 PowerShell，选择'以管理员身份运行'，然后执行此脚本。" -ForegroundColor Yellow
    exit 1
}

# ============================================================
# 备份 hosts 文件
# ============================================================
function Backup-Hosts {
    param(
        [string]$Source,
        [string]$DestinationDir
    )
    
    if (-not (Test-Path $Source)) {
        Write-Host "hosts 文件不存在: $Source" -ForegroundColor Red
        exit 1
    }
    
    # 检查文件大小，避免备份空文件
    $fileSize = (Get-Item $Source).Length
    if ($fileSize -eq 0) {
        Write-Host "警告：hosts 文件为空（0字节），跳过备份。" -ForegroundColor Yellow
        Write-Host "请手动恢复 hosts 文件后重试。" -ForegroundColor Yellow
        return $null
    }
    
    if (-not (Test-Path $DestinationDir)) {
        New-Item -ItemType Directory -Path $DestinationDir -Force | Out-Null
        Write-Host "创建备份目录: $DestinationDir" -ForegroundColor Green
    }
    
    $timestamp = Get-Date -Format "yyyy-MM-dd_HHmmss"
    $backupFile = Join-Path $DestinationDir "hosts_$timestamp.txt"
    
    Copy-Item -Path $Source -Destination $backupFile -Force
    Write-Host "已备份 hosts 文件到: $backupFile" -ForegroundColor Green
    return $backupFile
}

# ============================================================
# 查询域名 IP（通过多个公共 DNS 服务器，避免 DNS 污染）
# ============================================================
function Resolve-DomainIP {
    param(
        [string]$Domain,
        [string[]]$Servers
    )
    
    $allIPs = @()
    
    foreach ($server in $Servers) {
        try {
            # 使用指定 DNS 服务器解析，绕过本地 DNS 污染
            $dnsResult = Resolve-DnsName -Name $Domain -Type A -Server $server -ErrorAction Stop
            $ipList = $dnsResult | Where-Object { $_.QueryType -eq 'A' } | Select-Object -ExpandProperty IPAddress
            if ($ipList) {
                $allIPs += $ipList
            }
        } catch {
            # 单个 DNS 服务器失败时继续尝试下一个
            continue
        }
    }
    
    # 去重
    $uniqueIPs = $allIPs | Sort-Object -Unique
    
    if ($uniqueIPs.Count -eq 0) {
        Write-Warning "所有 DNS 服务器均无法解析 $Domain"
        return $null
    }
    
    # 返回所有可用 IP（去重后）
    return $uniqueIPs
}

# 更新 hosts 文件
function Update-HostsFile {
    param(
        [string]$HostsPath,
        [hashtable]$DomainIPs
    )
    
    # 读取现有 hosts 内容（使用 .NET API 保证编码正确）
    $hostsRaw = [System.IO.File]::ReadAllText($HostsPath)
    $hostsContent = $hostsRaw -split "`r?`n"
    
    # 安全检查：如果读取到的内容为空，终止写入以保护文件
    if ($hostsRaw.Trim().Length -eq 0) {
        Write-Host "" -ForegroundColor Red
        Write-Host "错误：hosts 文件当前为空！" -ForegroundColor Red
        Write-Host "为防止覆盖，请先手动恢复 hosts 文件：" -ForegroundColor Yellow
        Write-Host "  备份目录: $env:USERPROFILE\Documents\hostbackup\" -ForegroundColor Gray
        Write-Host "  复制最新的备份文件到 C:\Windows\System32\drivers\etc\hosts" -ForegroundColor Gray
        exit 1
    }
    
    # 移除旧的 GitHub 条目（包括分隔注释行）
    $newContent = $hostsContent | Where-Object {
        $line = $_.Trim()
        # 移除 GitHub 段落标记
        if ($line -match "^#\s*GitHub\s+Hosts" -or $line -match "^#\s*End\s+GitHub\s+Hosts") {
            return $false
        }
        # 跳过其他注释行
        if ($line.StartsWith("#")) {
            return $true
        }
        # 检查是否为 GitHub 相关条目
        $isGitHub = $false
        foreach ($domain in $DomainIPs.Keys) {
            if ($line -match "^[\d\.]+\s+$([regex]::Escape($domain))") {
                $isGitHub = $true
                break
            }
        }
        return -not $isGitHub
    }
    
    # 添加新的 GitHub 条目（带分隔注释）
    $timestamp = Get-Date -Format "yyyy-MM-dd HH:mm:ss"
    $githubEntries = @()
    $githubEntries += "# GitHub Hosts - 更新时间: $timestamp"
    foreach ($domain in $DomainIPs.Keys) {
        $ip = $DomainIPs[$domain]
        if ($ip) {
            $githubEntries += "$ip`t$domain"
        }
    }
    $githubEntries += "# End GitHub Hosts"
    
    # 合并内容并进行写入前安全检查
    $finalContent = @($newContent) + @($githubEntries)
    $finalContent = $finalContent | Where-Object { $_ -ne $null }
    
    if ($finalContent.Count -eq 0) {
        Write-Host "" -ForegroundColor Red
        Write-Host "错误：合并后的内容为空，已跳过写入以保护 hosts 文件！" -ForegroundColor Red
        exit 1
    }
    
    # 先写入临时文件，验证后再替换（原子写入，防止中途失败导致文件清空）
    $tempFile = [System.IO.Path]::GetTempFileName()
    try {
        ($finalContent -join "`r`n") | Set-Content -Path $tempFile -Encoding ASCII -ErrorAction Stop
        $tempSize = (Get-Item $tempFile).Length
        if ($tempSize -eq 0) {
            Write-Host "错误：临时文件写入后为空，已跳过！" -ForegroundColor Red
            exit 1
        }
        # 复制临时文件到 hosts（原子操作）
        Copy-Item -Path $tempFile -Destination $HostsPath -Force -ErrorAction Stop
        Write-Host "已更新 hosts 文件，添加了 $($DomainIPs.Count) 个 GitHub 条目。" -ForegroundColor Green
    } finally {
        if (Test-Path $tempFile) { Remove-Item $tempFile -Force -ErrorAction SilentlyContinue }
    }
}

# ============================================================
# 验证 hosts 文件写入结果
# ============================================================
function Verify-HostsFile {
    param(
        [string]$HostsPath,
        [hashtable]$DomainIPs
    )
    
    if (-not (Test-Path $HostsPath)) {
        Write-Host "验证失败：hosts 文件不存在！" -ForegroundColor Red
        return $false
    }
    
    $content = [System.IO.File]::ReadAllText($HostsPath)
    if ($content.Trim().Length -eq 0) {
        Write-Host "验证失败：hosts 文件为空！" -ForegroundColor Red
        return $false
    }
    
    # 检查关键域名是否都已写入
    $missingDomains = @()
    foreach ($domain in $DomainIPs.Keys) {
        if ($content -notmatch [regex]::Escape($domain)) {
            $missingDomains += $domain
        }
    }
    
    if ($missingDomains.Count -gt 0) {
        Write-Host "验证警告：以下域名未在 hosts 中找到: $($missingDomains -join ', ')" -ForegroundColor Yellow
        return $false
    }
    
    Write-Host "验证通过：hosts 文件包含所有 $($DomainIPs.Count) 个 GitHub 域名。" -ForegroundColor Green
    return $true
}

# 主程序
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "       GitHub Hosts 更新工具" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "hosts 文件路径: $HostsPath" -ForegroundColor Gray
Write-Host "备份目录:       $BackupDir" -ForegroundColor Gray
Write-Host "DNS 服务器:     $($DNSServers -join ', ')" -ForegroundColor Gray
Write-Host "待解析域名数:   $($GitHubDomains.Count)" -ForegroundColor Gray
Write-Host ""

# 1. 预检查 hosts 文件大小
if ((Test-Path $HostsPath) -and ((Get-Item $HostsPath).Length -eq 0)) {
    Write-Host "" -ForegroundColor Red
    Write-Host "错误：hosts 文件为空（0字节），脚本无法安全运行！" -ForegroundColor Red
    Write-Host "请先从备份恢复 hosts 文件：" -ForegroundColor Yellow
    Write-Host "  备份目录: $BackupDir" -ForegroundColor Gray
    exit 1
}

# 2. 备份
$backupFile = Backup-Hosts -Source $HostsPath -DestinationDir $BackupDir
if ($null -eq $backupFile) {
    Write-Host "备份失败，脚本终止。" -ForegroundColor Red
    exit 1
}

# 3. 查询 IP
$domainIPs = @{}
$failedDomains = @()
foreach ($domain in $GitHubDomains) {
    Write-Host "正在解析 $domain ..." -ForegroundColor Yellow
    $ipList = Resolve-DomainIP -Domain $domain -Servers $DNSServers
    if ($ipList) {
        # 使用第一个 IP
        $selectedIP = $ipList[0]
        $domainIPs[$domain] = $selectedIP
        if ($ipList.Count -gt 1) {
            Write-Host "  $domain -> $selectedIP (共 $($ipList.Count) 个IP: $($ipList -join ', '))" -ForegroundColor Gray
        } else {
            Write-Host "  $domain -> $selectedIP" -ForegroundColor Gray
        }
    } else {
        $failedDomains += $domain
        Write-Host "  $domain -> 解析失败" -ForegroundColor Red
    }
}

Write-Host ""
if ($domainIPs.Count -eq 0) {
    Write-Host "未解析到任何 GitHub IP，退出。" -ForegroundColor Red
    Write-Host "请检查网络连接是否正常。" -ForegroundColor Yellow
    exit 1
}

Write-Host "成功解析 $($domainIPs.Count)/$($GitHubDomains.Count) 个域名。" -ForegroundColor Green
if ($failedDomains.Count -gt 0) {
    Write-Host "以下域名解析失败: $($failedDomains -join ', ')" -ForegroundColor Yellow
}
Write-Host ""

# 4. 更新 hosts 文件
Update-HostsFile -HostsPath $HostsPath -DomainIPs $domainIPs

# 5. 验证写入结果
Verify-HostsFile -HostsPath $HostsPath -DomainIPs $domainIPs

# 6. 刷新 DNS 缓存
Write-Host "正在刷新 DNS 缓存..." -ForegroundColor Yellow
try {
    Clear-DnsClientCache
    Write-Host "DNS 缓存已刷新。" -ForegroundColor Green
} catch {
    Write-Warning "无法刷新 DNS 缓存: $_"
}

Write-Host ""
Write-Host "============================================" -ForegroundColor Cyan
Write-Host "  更新完成！请尝试访问 https://github.com" -ForegroundColor Cyan
Write-Host "============================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "如仍有问题，请尝试:" -ForegroundColor Yellow
Write-Host "  1. 清除浏览器缓存后重试" -ForegroundColor Gray
Write-Host "  2. 更换 VPN/代理 节点" -ForegroundColor Gray
Write-Host "  3. 等待几分钟后重新运行此脚本" -ForegroundColor Gray
Write-Host "请尝试访问 GitHub 测试连接。" -ForegroundColor Yellow
Write-Host "如果仍有问题，请检查网络连接或尝试使用 VPN。" -ForegroundColor Yellow