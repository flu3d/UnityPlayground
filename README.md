# Unity Playground

基于 Unity 的游戏项目模板，集成了 ArkSharp 和多个开源插件，提供完整的游戏开发脚手架。

## 开发环境

- Unity 2022.3.62f2c1 (LTS)
- URP 14.0.12
- VSCode / Cursor

## 集成插件

### 运行时插件

- [ArkSharp](https://github.com/flu3d/arksharp) C# 开发工具箱
- [UniTask](https://github.com/Cysharp/UniTask) 高性能异步编程框架
- [YooAsset](https://github.com/tuyoogame/YooAsset) 资源管理与热更新框架
- [Ingame Debug Console](https://github.com/yasirkula/UnityIngameDebugConsole) 游戏内调试控制台
- [Runtime Inspector](https://github.com/yasirkula/UnityRuntimeInspector) 运行时对象查看器
- [Loop Scroll Rect](https://github.com/qiankanglai/LoopScrollRect) 循环滚动列表优化

### 工具类插件

- [HybridCLR](https://github.com/focus-creative-games/hybridclr_unity) C# 热更新解决方案
- [Tri-Inspector](https://github.com/codewriter-packages/Tri-Inspector) Inspector 增强工具
- [CsprojModifier](https://github.com/Cysharp/CsprojModifier) 项目文件修改器（支持 C# 10）
- [NuGetForUnity](https://github.com/GlitchEnzo/NuGetForUnity) NuGet 包管理
- [ParrelSync](https://github.com/VeriorPies/ParrelSync) 多客户端本地测试

## 项目结构

- `Assets/Scripts/`：`Framework`（框架层，可热更新）、`Gameplay`（玩法层，可热更新）与 `Editor`
- `Assets/Content/`：游戏内容资源（蓝图与美术资产）

完整目录结构与开发约定见 [AGENTS.md](AGENTS.md)。

## 许可证

本项目模板采用 MIT 许可证，可自由用于商业和非商业项目。
