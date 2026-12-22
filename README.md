# AI Quota Taskbar

超轻量的 Windows 10/11 任务栏 AI 额度挂件，贴合在通知区托盘左侧，采用「矢量图标 + 金额 + 细进度条」极简设计，实时展示 [Sub2API](https://github.com/Wei-Shaw/sub2api) 等兼容 `/v1/usage` 接口的网关额度。

![任务栏演示效果](docs/preview-taskbar.png)

## 特性

- **单文件、零依赖**：基于 Windows 内置 .NET Framework 4.8 `csc.exe` 编译，单个约 61 KB 的 `.exe`，免安装运行时、免管理员权限、免 COM 注册。
- **低资源占用**：静止时 `0%` CPU，常驻内存约 `33 MB`；30 秒后台静默刷新，内容无变化时跳过重绘。
- **锐利渲染**：使用 `Segoe UI` Regular + GDI ClearType 亮度蒙版合成，像素对齐进度条，透明分层窗口上同样清晰。
- **稳定贴合任务栏**：通过 `GWLP_HWNDPARENT` 将 `Shell_TrayWnd` 设为 Owner 窗口，点击任务栏不闪烁；支持 DPI 缩放、全屏应用自动隐藏、Explorer 重启自动重挂、浅/深色任务栏主题自适应。
- **金额直显与预警**：直接显示剩余或已用金额（`< 1000` 保留小数，`>= 1000` 取整）；剩余低于 `20%`（或已用高于 `80%`）进度条变橙，低于 `5%`（或高于 `95%`）变红。
- **现代深色 UI**：圆角悬停详情卡片、带勾选标记的右键菜单、无边框圆角设置弹窗，全部自定义绘制、零第三方 UI 库。
- **本机安全**：`API Key` 仅保存在程序同目录的 `config.json`，不打印日志、不上传第三方。

<p>
  <img src="docs/preview-popup.png" alt="悬停详情卡片" width="290" />
  &nbsp;&nbsp;
  <img src="docs/preview-menu.png" alt="右键菜单" width="180" />
</p>

![设置弹窗](docs/preview-settings.png)

## 快速开始

1. 前往 [Releases](https://github.com/Josoen/ai-quota-taskbar/releases) 下载 `AiQuotaTaskbar.exe`，放到任意目录后双击运行。
2. 首次启动未配置时，任务栏显示 `KEY`。**右键挂件 → 设置…**，填入：
   - **网关地址**：你的 Sub2API 网关根地址（例如 `https://your-sub2api-host`）
   - **API Key**：你的 `sk-...` 密钥
3. 点击 **测试连接** 确认返回正常，再点击 **保存**。

## 交互说明

- **悬停 / 左键单击**：弹出详情卡片，查看各时间窗口剩余/已用/总额、进度条、今日请求数、Tokens、RPM / TPM 和最近刷新时间。
- **左键按住横向拖动**：沿任务栏左右调整偏移（可避开其他任务栏挂件），松手自动写入 `config.json` 的 `OffsetX`。
- **右键菜单**：立即刷新、设置、切换「显示剩余金额 / 显示已用金额」、开机自启、编辑 `config.json`、重新加载配置、重置位置、查看日志、退出。

## 配置说明（`config.json`）

程序首次运行会在同目录生成 `config.json`（也可参考 `config.example.json`）：

| 字段 | 默认值 | 说明 |
| --- | --- | --- |
| `BaseUrl` | `""` | 网关根地址（不含 `/v1/usage`），支持 HTTP/HTTPS（TLS 1.2） |
| `ApiKey` | `""` | `sk-...` 密钥，仅保存在本机 |
| `Timezone` | `"Asia/Shanghai"` | 查询时区参数 |
| `Window` | `"auto"` | 展示窗口：`auto` / `1d` / `5h` / `7d` / `quota` |
| `DisplayMode` | `"remaining"` | 金额口径：`remaining`（剩余金额）/ `used`（已用金额） |
| `RefreshSeconds` | `30` | 自动刷新间隔（秒，范围 `5–3600`） |
| `TimeoutSeconds` | `12` | 请求超时时间（秒，范围 `3–60`） |
| `MaxSlots` | `2` | 任务栏最多并排显示几格（`1` 或 `2`） |
| `Currency` | `"$"` | 货币符号前缀 |
| `Decimals` | `2` | 小数位数（`0–4`；金额 `>= 1000` 时任务栏自动取整） |
| `DailyLimit` | `null` | 当接口未返回限额窗口时可手动指定日上限 |
| `OffsetX` | `0` | 相对通知区托盘左边缘向左偏移像素 |
| `Mock` | `false` | 设为 `true` 使用演示数据，不联网 |
| `Theme` | `"auto"` | 主题：`auto` / `dark` / `light` |

## 接口兼容性

请求格式：

```http
GET {BaseUrl}/v1/usage?timezone=Asia/Shanghai
Authorization: Bearer {ApiKey}
Accept: application/json
```

解析优先级：

1. `rate_limits[]`（按 `1d` → `5h` → `7d` → `30d` → `quota` 自动选取最多 `MaxSlots` 格）
2. `subscription`（`daily_limit_usd` / `weekly_limit_usd` / `monthly_limit_usd`）
3. `quota`（`limit` / `total` / `used` / `remaining`）
4. 手动配置的 `DailyLimit`

## 从源码构建

需要 Windows 10/11（系统自带 `.NET Framework 4.x` 编译器 `csc.exe`，无需额外安装 SDK 或 NuGet）：

```bat
git clone https://github.com/Josoen/ai-quota-taskbar.git
cd ai-quota-taskbar
build.bat
```

构建成功后在同目录生成 `AiQuotaTaskbar.exe`。

## 项目结构

```text
ai-quota-taskbar/
├─ Config.cs            # 配置读写、开机自启注册表、滚动日志
├─ UsageClient.cs       # /v1/usage HTTP 请求、多格式解析与演示数据
├─ UiTheme.cs           # 深/浅色主题色板、自绘菜单/按钮/输入框/下拉/开关
├─ WidgetApp.cs         # Win32 分层挂件、ClearType 文本合成、悬浮卡片与设置弹窗
├─ build.bat            # 单命令编译脚本
├─ config.example.json  # 配置模板
├─ docs/                # README 演示截图
└─ LICENSE              # MIT 许可证
```

## 常见问题

- **显示 `KEY`**：未配置 `BaseUrl` 或 `ApiKey`，右键挂件 → **设置…** 填写并保存。
- **提示 `INVALID_API_KEY`**：Key 拼写错误、已过期或已停用。
- **提示连接超时 / 无法连接网关**：检查网络与网关地址是否可达；错误日志保存在同目录 `ai_quota.log`。
- **与任务栏其他挂件重叠**：直接按住左键往左拖动，或在设置弹窗中调大 `左移偏移（px）`。
- **开机自启**：右键菜单勾选「开机自启」，写入当前用户的 `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`。

## License

[MIT](LICENSE)
