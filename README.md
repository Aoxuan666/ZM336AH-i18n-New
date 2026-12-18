# ZM336AH 新版多语言工程

基于 ZM336AH.rar 的源码，合入 [ZM336AH-Multilingual v2.2.1](https://github.com/Aoxuan666/ZM336AH-Multilingual/commit/db6c26b) 的多语言和界面更新。保留新版的 SystemParamHelper、激光测高计算、Mark 识别、切割和连续入料流程。原版已移除的 Z、Z2 标准铣刀直径选择框保持移除。

## 语言资源

简体中文内置，其他 13 种语言使用 ZMSYSTEM/Languages 下的 JSON 文件。语言包版本 3.2.1.7，每包 4199 个键。补充了连续入料、阻挡气缸、Mark 分组与超时、标靶偏差、断刀和滑刀检查等消息。新增译文同步到 Tools/I18nSyncTool 下的 CSV。

切换语言后，界面和后续消息使用所选语言，历史日志保留生成时的内容。语言设置保存在运行目录 Config/language.ini。外部语言包缺失时使用程序内嵌资源。现场定制语言包请先备份，同时注意版本较旧的包会由内嵌词条覆盖。

## 在 Windows 上构建

1. 使用 Visual Studio 2022 的 .NET 桌面开发工作负载和 .NET Framework 4.7.2 开发包。
2. 从原始工程包恢复根目录 lib 和 packages。将原包 ZMSYSTEM/bin/Debug/Seprays.VisionCut.dll 复制到本工程 Seprays.VisionCut/bin/Debug/ 下。仓库不包含二进制依赖、现场数据库、设备参数及生成目录。
3. 在开发者命令行运行下列命令。第二条命令需要 PowerShell 7，仅读取编译产物进行语言检查。

~~~powershell
MSBuild.exe ZMQX.sln /t:Rebuild /p:Configuration=Debug /p:Platform=x64 /m
pwsh -NoProfile -File Tools/Test-Languages.ps1
~~~

## 离线验证

可单独构建[离线预览](OfflinePreview/使用说明.md)，无需启动设备主程序。安装 Python 3.9 和 lxml 后执行以下命令。

~~~powershell
py -3.9 OfflinePreview/build.py
OfflinePreview/bin/ZM336Preview.exe --check
~~~

结果保存在 OfflinePreview/bin/检查结果/report.txt。离线验证覆盖界面加载、导航、语言切换和部分轴参数布局。真机联调还需核对现场权限、MES 连接、相机、实际传感器事件及报警显示。
