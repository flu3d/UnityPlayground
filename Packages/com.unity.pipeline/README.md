# Unity Pipeline Package (2022适配版)

![Unity CLI](https://cdn.sanity.io/images/fuvbjjlp/production/68cfaba185f7254d79ebe03fd6de2337ad8e76a9-1173x487.png)

> [认识 Unity CLI：在终端里操作 Unity](https://unity.com/cn/blog/meet-the-unity-cli)
>
> 开发越来越多地发生在终端——脚本里、CI 里，乃至 AI 代理手中。Unity CLI 顺势而生：一个快速、统一的 `unity` 命令，把 Unity 由外及内地带进终端——安装与管理编辑器、用脚本驱动运行中的编辑器，甚至无需重新编译即可在工程内执行 C#。

---

> ⚖️ **免责声明**
>
> 本仓库包含从 Unity Registry 获取并经修改的 Unity Pipeline 包，作为 Unity 2022 的兼容性适配与技术参考，仅供公司内部评估和使用。Unity CLI 及其下载的二进制文件均为 Unity Technologies 的财产，仍受 Unity 适用的许可条款、服务条款及第三方许可证约束。
>
> 本仓库无意替代 Unity Technologies 提供的任何官方软件或软件包。原始软件包及其中的源代码、二进制文件和其他受保护材料，仍受其适用的许可条款、服务条款及第三方许可证约束。本仓库的内部使用不授予任何超出上述条款的复制、修改或分发权利；使用者应自行确认已通过合法渠道取得相关软件包及必要授权。
>
> 本项目与 Unity Technologies 无关联，亦未获其赞助、认可或授权。“Unity”及相关名称、标识和商标均归 Unity Technologies 或其关联方所有；本仓库中对其的提及仅用于识别兼容目标，不构成任何商标使用许可。
>
> 本仓库按“现状”提供，不提供任何明示或默示保证，包括但不限于适销性、特定用途适用性、非侵权性、稳定性、安全性或与任何 Unity 版本的兼容性保证。使用者应在隔离环境中自行测试，并自行承担使用、修改、构建、分发或部署本项目所产生的一切风险与责任。
>
> 本声明不构成法律意见。如计划将本仓库或其中包含 Unity 原始代码或其衍生内容的材料提供给公司以外的任何第三方，请事先取得合格法律顾问及相关权利人的确认。

---

## 自动安装

请让 Agent 阅读并执行 [自动安装说明](INSTALL_FOR_AGENT.md)，将会自动安装 CLI、Pipeline 包和相关技能。

---

## 手动安装

### 🛠️ 安装 Unity CLI

The Pipeline package is driven through the `unity` CLI.

#### ✅ 官方安装方法

```
# macOS / Linux
curl -fsSL https://public-cdn.cloud.unity3d.com/hub/prod/cli/install.sh | UNITY_CLI_CHANNEL=beta bash
```

```
# Windows (PowerShell)
$env:UNITY_CLI_CHANNEL='beta'; irm https://public-cdn.cloud.unity3d.com/hub/prod/cli/install.ps1 | iex
```

安装完成后，运行 `unity --version` 确认版本。

#### ⚠️ 修改版安装方法（网络被重定向时）

**如果装到的版本号低于 `1.0.0`（例如 `0.1.0`）**，说明官方下载地址在你的网络里被重定向了。此时请改用「**指定版本号 + 修改版安装脚本**」重新安装——该脚本会跳过校验，重新按「当前已知最新版本」`1.0.0-beta.3` 进行安装：

```
# macOS / Linux
curl -fsSL https://raw.githubusercontent.com/rocwood/unity-cli-2022-mod/main/cli/install.sh | UNITY_CLI_CHANNEL=beta UNITY_CLI_VERSION=1.0.0-beta.3 bash
```

```
# Windows (PowerShell)
$env:UNITY_CLI_CHANNEL='beta'; & ([scriptblock]::Create((irm https://raw.githubusercontent.com/rocwood/unity-cli-2022-mod/main/cli/install.ps1))) -Target 1.0.0-beta.3
```

---

### 📦 安装 Pipeline 包

#### ✅ 官方安装方法（适用于 Unity 6.0+）

```
# 默认作用于当前目录
unity pipeline install

# 或指定工程路径：
unity pipeline install --project-path /path/to/your/unity/project
```

#### ⚠️ Unity 2022 安装方法

**注意**：官方命令无法在 Unity 2022 工程中直接安装 Pipeline。请改用 Package Manager 从公司 Git 仓库安装：

- 打开 Unity 编辑器菜单 **Window → Package Manager**
- 点击左上角的 **+**，选择 **Add package from git URL...**，
- 填入本仓库地址：`https://github.com/flu3d/com.unity.pipeline.git`

---

## Connect to a running Editor

Run `unity command` with no command name to connect to a Unity instance and list its available commands:

```bash
# Auto-discover a Unity instance from the current directory
unity command

# Connect to a specific project
unity command --project-path /path/to/your/unity/project
```

Click [here](Documentation~/connectivity.md) for more details on Connectivity troubleshooting.

## Connect to a running Player (Runtime)

To target a running development Player instead of the Editor, use `--runtime` (by process name) or `--runtime-path` (by the location of the runtime port file). These options go **after** `command` and **before** the command name.

```bash
# By Player process/executable name
unity command --runtime MyGame.exe runtime_status

# By the path where the runtime port file is located
unity command --runtime-path <path> runtime_status
```

`--runtime-path` points to where the `.unity-pipeline-runtime-port` file lives:

- **Windows** — the port file sits next to the Player executable:

  ```bash
  unity command --runtime-path "C:\Builds\MyGame" runtime_status
  ```

- **macOS** — pass the path to the `.app` bundle:

  ```bash
  unity command --runtime-path "/Users/me/Builds/MyGame.app" runtime_status
  ```

Click [here](Documentation~/connectivity.md) for more details on Connectivity troubleshooting.

## Documentation

For the full command reference, connectivity details, runtime setup, and hot-reload guides, see the [Pipeline documentation](Documentation~/index.md).

## License

com.unity.package is licensed under the Unity Companion License. See [LICENSE.md](LICENSE.md) for more legal information.

## Contributions to this repository

We are not accepting pull requests at this time. If you find an issue with the package or would like to request a new feature, please submit a [GitHub issue](https://github.com/Unity-Technologies/com.unity.pipeline/issues).
