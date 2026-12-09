# Better Song Search（更好搜歌）

搜索、下载和播放歌曲，现在少 100% 的折磨！

> 本仓库是 Better Song Search 的简体中文汉化版（汉化：super-lsp），基于上游 `0.8.1`（游戏 1.40.x / BSML 1.12.x）。
> 插件 `id` 保持 `BetterSongSearch` 不变，游戏内显示名为「更好搜歌」；与原版直接替换安装即可。

---

本汉化基于上游 `0.8.1`（游戏 1.40.x）。如果你需要其他游戏版本的插件，可到[上游 Releases](https://github.com/kinsi55/BeatSaber_BetterSongSearch/releases)下载原版。

## 安装

#### 汉化版下载见 [本仓库 Releases](https://github.com/super-lsp/BeatSaber_BetterSongSearch_CN/releases)，把文件拖进对应目录即可

### 依赖

- [SongDetailsCache](https://github.com/kinsi55/BeatSaber_SongDetails/releases/latest)（ModAssistant 中可安装）
- BeatSaberMarkupLanguage（ModAssistant 中可安装）
- SongCore（ModAssistant 中可安装）

## 功能

- 丰富的[筛选 / 搜索 / 排序选项](#截图)，支持创建 / 加载筛选预设
- 一眼就能看到尽可能多信息的超赞 UI
- 还没下载的歌曲可以直接预览 😮
- 使用本地缓存的数据库（通过 SongDetailsCache），所有输入几乎即时生效——代价是**最近几小时刚上传的歌曲搜不到**
- **在多人游戏大厅里也能打开！**
- 想发现新歌时，可以按当前筛选条件随机抽歌
- 下载队列 / 下载历史，直到游戏关闭前都会保留
- 可以直接从搜索结果开始游玩，不用下载后再手动去找
- 如果下载失败，会自动重试

## 截图

![汉化后界面](Screenshots/zh-overview.png)

> 本汉化版实机画面：筛选面板与歌曲列表均已汉化（含修复后的标签布局）。

## 计划中的功能

- 下载历史或许会持久化到游戏重启之后？还不确定是否有必要

## 下载与文档

- 汉化版 DLL / zip：见本仓库 Releases（`v0.8.1-zh`）或 `dist/` 目录
- 安装说明：[docs/安装说明.md](docs/安装说明.md)
- 汉化实现说明：[docs/汉化说明.md](docs/汉化说明.md)
- 术语表：[docs/术语表.md](docs/术语表.md)
- 交付证明（红绿测试/产物哈希/实机截图）：[docs/交付证明.md](docs/交付证明.md)

## 更新记录

- **2026-12-09**：修复搜索列表个别歌名重叠/叠字问题。
  - 原因：BeatSaver/SongDetailsCache 中部分曲目的作者名、歌名含 `\r`、零宽空格、方向标记、BOM、
    行分隔符 U+2028 / 段分隔符 U+2029 等不可见字符，TextMeshPro 按换行/回车重绘，导致文字叠加。
  - 修复：新增 `Util/SongTextSanitizer`，统一清理控制字符、Format 字符、行/段分隔符并合并空白；
    应用于搜索列表标题/谱师、已选歌曲作者/歌名、下载历史歌曲名。
  - 下载见 Release `v0.8.1-zh` 的最新附件（sha256 前缀 `8d81779d`）。
- **2026-12-09**：修复「上传详情」弹窗里「模式」行过长时超出框。
  - 原因：模式列表放在左侧 25 宽的窄列中，特性和数量较多时文本宽度超过列宽，向弹窗左右溢出。
  - 修复：模式名缩写（Standard→Std、OneSaber→One、NoArrows→NA、Lawless→Law）、最多 28 字符并省略号、
    字号 2.6、单行 Ellipsis；实测 5 种模式显示 `5xStd, 5xOne, 5xNA, 5xLaw`，不再溢出。

## 汉化说明

- 翻译范围为玩家可见 UI：11 个 BSML 视图（筛选、歌单、下载历史、设置、批量下载、播放列表创建、预设、类型筛选、上传详情等）、C# 动态文案、下拉选项与排序显示名，以及 `manifest.json` 的描述。
- 游戏内字体：BSML 1.12.x 会移除游戏自带的中日韩 fallback 字体，本汉化内置了代码级中文 fallback（微软雅黑 / 宋体 / 微软正黑），因此单独安装本插件也能正常显示中文。
- 上游以后更新（如 0.8.2+）需要重新合并文案；汉化验收脚本见工作区 `projects/BetterSongSearch/tools/verify_zh.py`。
