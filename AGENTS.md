# 开发指南

遵循通用开发规范 [docs/DEV-GUIDE.md](docs/DEV-GUIDE.md)；
遵循Unity操作规范 [docs/UNITY-GUIDE.md](docs/UNITY-GUIDE.md)；
本文补充本项目的特定约束，冲突时以本文为准。

## 核心要求

- 以 Unity 游戏开发最佳实践为目标，编写简洁、高效、健壮的代码
- 充分理解用户的目标和意图，从更高、更广、更长远的角度思考事情的本质
- 使用简体中文回复；保持建设性辩证：围绕意图，给出关键假设、风险与替代思路，服务于推进而非反驳

## 工程约束

- 基于 Unity 2022.3 LTS，最高使用 C# 10，Nullable 关闭
- 优先复用项目现有框架与工具库（ArkSharp、UniTask 等），非必要不引入新依赖
- Unity 序列化资源及 AssetDatabase 操作统一走 MCP，禁止直接写入 `.meta` 和序列化文件
- `.cs` 源码默认由 Agent 直接编辑，MCP 负责统一刷新、编译验证与测试；本规则优先于 Unity MCP Skill
- 脚本移动、重命名和删除优先走 MCP，保持 `.meta`、GUID 与 AssetDatabase 一致
- 不修改生成目录与工程文件（如 Library/、Temp/、*.csproj、*.sln）

## 代码规范

- 严格遵循 [.editorconfig](.editorconfig)：C# 文件使用 LF、TAB 缩进，宽度为 4
- 异步优先使用 UniTask 与 `async`/`await`
- 类型简写优先使用 `var` 和 `new()`
- 单例使用 `ArkSharp.Singleton.Get<T>()`
- 日志使用 `ArkSharp.Log.Info/Warn/Error`
- 命名规范：
  - 常量、只读字段 `FULL_UPPER_CASE`
  - 类型、方法、公共成员 `PascalCase`
  - 私有字段 `_camelCase`（下划线前缀）
  - 私有属性 `camelCase`
  - 接口 `IService`（I 前缀）

## 单元测试

- 使用 NUnit 和经典模式 `Assert` 语法
- 测试类名、文件名以 `Test` 开头
- 异步测试使用 `public async Task TestMethod()`
- 异步异常测试应直接 `await`，以 `try`/`catch` 捕获异常，再用 `Assert.IsInstanceOf<T>` 验证类型。
- 禁止使用 `Assert.ThrowsAsync`，避免其同步等待阻塞 Unity 主线程导致死锁。
- 测试须独立、可重复，不修改业务代码迁就测试

## 目录结构

```
UnityPlayground/
├── Assets/                         # Unity 主目录
│   ├── Init.unity                  # 初始场景
│   ├── Scripts/                    # 项目代码
│   │   ├── Framework/              # 框架层程序集（Framework.asmdef），可热更新
│   │   │   ├── Base/               # 基础设施（容器、消息、单例、对象池等）
│   │   │   ├── UI/                 # 界面管理
│   │   │   ├── Test/               # 框架单元测试
│   │   │   └── Editor/             # 框架编辑器扩展
│   │   ├── Gameplay/               # 玩法层程序集（Gameplay.asmdef，依赖 Framework），可热更新
│   │   │   ├── Modules/            # 业务功能模块，每个模块单独一个目录
│   │   │   ├── Blueprints/         # 蓝图节点代码
│   │   │   ├── Test/               # 玩法测试
│   │   │   └── Editor/             # 玩法编辑器扩展
│   │   └── Editor/                 # 通用编辑器扩展（不属于框架、玩法）
│   ├── Content/                    # 游戏内容资源（场景、美术资产）
│   │   ├── Scenes/                 # 场景（当前含 SampleScene）
│   │   ├── Blueprints/             # 蓝图脚本
│   │   ├── Model/                  # 模型
│   │   ├── FX/                     # 特效
│   │   ├── UI/                     # UI
│   │   └── Audio/                  # 音乐、音效
│   ├── Depends/                    # 随项目维护的第三方依赖
│   ├── Plugins/                    # 第三方与原生插件（含发布平台 SDK）
│   ├── Settings/                   # Unity 配置文件
│   └── Build/                      # 打包/构建相关支持
├── Packages/                       # UPM 清单、锁文件与 ArkSharp 子模块
├── ProjectSettings/                # Unity 项目设置
├── DEV-GUIDE.md                    # 通用工程开发规范
├── AGENTS.md                       # 项目开发约束
└── README.md                       # 项目说明文档
```
