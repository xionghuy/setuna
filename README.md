# 免责声明
- [官方网站](http://www.clearunit.com/clearup/setuna2)（地址已挂）
- 官方已不再维护该软件，本人基于高分屏截图不全原因，优化并维护该软件，如有侵权请联系删除！

---

## 介绍
A best screenshot small tool (support high dpi screenshots) 

一款好用的截图小工具（支持高分屏截图）

---

## 版本说明
- **SETUNA 3.x 版本的运行要求**（持续更新）([最新版 3.x 下载链接](https://github.com/tylearymf/SETUNA2/releases))
  
  - Windows 10 14393 及以上
  
    - ###### 查看Win10系统版本：设置 -> 系统 -> 关于 -> Windows 规格详情页里的 操作系统版本
  
  - 安装 .Net Framework 4.7 组件
- **SETUNA 2.x 版本的运行要求**（停止维护）([最后一版 2.x 下载链接](https://github.com/tylearymf/SETUNA2/releases/tag/2.6.0))
  
  - 安装 .Net Framework 2.0 组件

**注意：**

- 如果系统不达要求的，**可以尝试使用 3.x 版本**，如果出现 **截图时屏幕会被缩小** 问题，那只能用回 2.x 版本.
- 3.x 的版本缓存格式变更了，所以如果之前使用的时 2.x 截取了一些图片的，可以通过保存到本地，再通过 3.x 粘贴出来。
- 如遇 **截图模糊**，请尝试打开 **杂项设置** -> **截图背景** -> **穿透截图**

---

## 功能说明
- 截图后，贴图右侧只显示三个小图标，从上到下依次为框选、画笔和提取文字。悬停可查看名称。工具栏随贴图移动，右侧空间不足时会优先移到空间更大的左侧。
  - **框选**　按住鼠标左键拖出红色空心矩形，按住 `Shift` 拖动可画正方形。
  - **画笔**　按住鼠标左键自由绘制红色线条。
  - 绘制时三个图标依次变为完成（`Enter`）、撤销（`Ctrl+Z`）和取消（`Esc`）。点击绿色对勾后，标记会合并到图片中，复制和保存时会保留。
  - **提取文字**　点击红色 T 图标可离线识别中英文。可以选中文字或点击“复制全部”，点击“收起”或按 `Esc` 返回工具栏。

  **单文件版**　解压后保留 `SETUNA.exe` 和 `SETUNA.exe.config`。升级时保留已有的 `SetunaConfig.xml` 用户设置，旧版的 `RapidOCR` 文件夹可以移除。首次使用文字识别或 WebP 图片时，程序会把所需组件释放到 `%LOCALAPPDATA%\SETUNA\Runtime`。删除该缓存后，下次使用时会自动重建。

  64 位 Windows 上的 x64 和 x86 程序都使用内置的 [RapidOCR-json](https://github.com/hiroi-sora/RapidOCR-json/releases/tag/v0.2.0) 与 PaddleOCR 的 PP-OCRv4 模型，无需另装 Python 或 Windows 语言包。32 位 Windows 上继续使用系统 OCR，需要安装相应语言包。

- 支持多台不同DPI显示器

  - ###### 如果是 **2.x** 版本，请前往 选项 -> 显示器DPI设置 中手动设置显示器的 DPI。

- 支持电脑重启后继续显示之前未关闭的截图（保留截图信息：位置、样式、层级）

- 支持配置开机启动、支持配置截图始终置顶

  - ###### 配置方法：选项- > 常规 -> 其他

- 点击任务栏程序图标激活一次所有截图 ，让其置顶

- 支持快捷键隐藏、显示所有截图

  - ###### 配置方法：选项 -> 截图设置
  
- 支持显示全屏十字光标

  - ###### 配置方法：选项 -> 杂项设置 -> 全屏十字光标样式

- 支持在截图中保留鼠标的显示

  - ###### 配置方法：选项 -> 杂项设置 -> 其他 -> 在截图中保留鼠标

- 支持显示放大镜以更准确的截取图片

  - ###### 配置方法：选项 -> 杂项设置 -> 其他 -> 显示放大镜

- 支持从网站上图片拖拽创建截图

  - ###### 从网站拖拽图片到某个截图中会自动创建截图（该功能需要联网，因为需要下载对应的网站图片）
  
- 支持从图片格式 **JPEG**、**PNG**、**PSD** 、**GIF**、**BMP**、**ICO**、**TIFF**、**WEBP**、**SVG**、**TGA** 中创建截图

---

## 从源码构建

用 Visual Studio 打开 `SETUNA.sln`，安装 .NET Framework 4.7 开发工具包。在解决方案平台中选择 `x64` 或 `x86`。首次调试可选择 `x86`，按 `F5` 启动。发布时选择 `Release`，构建生成的压缩包位于 `publish` 目录。

还原 NuGet 包并安装 7-Zip。首次构建时，MSBuild 会下载 RapidOCR-json v0.2.0 到 `packages` 目录，核对 SHA-256 后仅解压引擎与中英文模型，并将它们和许可声明嵌入主程序。离线构建时可提前把发行包 `RapidOCR-json_v0.2.0.7z` 放进该目录。程序运行时不会下载模型或上传截图。第三方许可见 [ThirdPartyNotices.txt](SETUNA/RapidOCR/ThirdPartyNotices.txt)。

## 目前已知问题
- 前往 [Projects](https://github.com/tylearymf/SETUNA2/projects/1) 标签查看

---

## 后续要加的功能
- 前往 [Projects](https://github.com/tylearymf/SETUNA2/projects/1) 标签查看

---

## 引用
- [JosePineiro/WebP-wrapper](https://github.com/JosePineiro/WebP-wrapper)
