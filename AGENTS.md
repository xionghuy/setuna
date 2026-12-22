## 发布 Momento

默认使用 MSBuild 构建 Momento/Momento.csproj 的 Release x64 和 x86 版本，通过 Costura 将依赖嵌入主程序。只交付 PackageMomento 生成的 ZIP，每个包仅含 Momento.exe 与 Momento.exe.config。不要直接压缩 bin 目录。发布前在没有外置 DLL 的干净目录验证两个版本。
