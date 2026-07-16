# GitHub Hosts 更新工具

## 功能
1. 自动备份 hosts 文件到用户文档目录的 `hostbackup` 文件夹
2. 通过多个公共 DNS 服务器（Google、Cloudflare 等）查询 GitHub 最新 IP，**绕过本地 DNS 污染**
3. 更新 hosts 文件，添加 GitHub 域名解析
4. 刷新 DNS 缓存

## 使用方法

### 方法一：双击运行批处理文件（推荐）
1. 双击运行 `Run-UpdateGitHubHosts.bat`
2. 如果 UAC 提示需要管理员权限，点击"是"
3. 等待脚本执行完成

### 方法二：手动运行 PowerShell 脚本
1. 以管理员身份打开 PowerShell
2. 导航到脚本所在目录
3. 执行命令：`.\Update-GitHubHosts.ps1`

## 脚本参数

| 参数 | 说明 | 默认值 |
|------|------|--------|
| `-HostsPath` | hosts 文件路径 | `C:\Windows\System32\drivers\etc\hosts` |
| `-BackupDir` | 备份目录 | `%USERPROFILE%\Documents\hostbackup` |
| `-GitHubDomains` | 待解析域名列表 | 脚本内置 16 个 GitHub 相关域名 |
| `-DNSServers` | 公共 DNS 服务器列表 | Google/Cloudflare/OpenDNS/DNS.SB |

### 自定义参数示例
```powershell
# 仅解析指定域名
.\Update-GitHubHosts.ps1 -GitHubDomains @("github.com", "gist.github.com")

# 指定 DNS 服务器
.\Update-GitHubHosts.ps1 -DNSServers @("8.8.8.8", "1.1.1.1")
```

## 备份文件
- 备份文件保存在：`%USERPROFILE%\Documents\hostbackup\`
- 文件名格式：`hosts_年-月-日_时分秒.txt`

## 注意事项
1. **需要管理员权限**才能修改 hosts 文件
2. 使用公共 DNS 服务器查询，可有效绕过 DNS 污染
3. 如果网络环境受限，可能需要配合 VPN 使用
4. 建议定期运行脚本以获取最新的 GitHub IP 地址

## 文件说明
| 文件 | 说明 |
|------|------|
| `Update-GitHubHosts.ps1` | PowerShell 主脚本 |
| `Run-UpdateGitHubHosts.bat` | 批处理启动器（自动请求管理员权限） |
| `README.md` | 本说明文件 |

## 故障排除
1. **PowerShell 执行策略报错**：
   ```powershell
   Get-ExecutionPolicy
   Set-ExecutionPolicy RemoteSigned -Scope CurrentUser
   ```
2. **无法解析域名**：检查网络连接，尝试手动 ping 公共 DNS 服务器
3. **更新后无法访问 GitHub**：
   - 清除浏览器缓存
   - 运行 `ipconfig /flushdns`
   - 检查 hosts 文件是否被安全软件锁定
   - 更换 VPN/代理节点后重新运行脚本