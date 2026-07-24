# Unity CLI / Pipeline：Agent 自动安装说明

本文档供 AI Agent 读取并执行，目标是完成以下三件事：

1. 安装并验证 Unity CLI（命令名为 `unity`）；
2. 安装修改版 `com.unity.pipeline` 包到当前工程；
3. 安装 `unity-pipeline` 技能及配套的 `UNITY-GUIDE.md` 到当前目录，并在 `AGENTS.md` 中引用。

## 第一步：定位 Unity 工程

将执行开始时的当前目录记为 `WORKSPACE_ROOT`。先检查该目录是否同时包含 `Assets`、`Packages`、`ProjectSettings`。
如果是，将其作为 `PROJECT_ROOT`；如果不是，则在其子目录中搜索 Unity 工程：只找到一个时将其作为 `PROJECT_ROOT`，找到多个时停止并询问用户要安装到哪个目录，一个也没找到时停止并报告。
最后确认 `PROJECT_ROOT/Packages/manifest.json` 存在且是合法 JSON。

所有路径都应正确处理空格。

## 第二步：安装 Unity CLI

先执行：

```shell
unity --version
```

有效版本包括 `1.0.0-beta.2` 和 `1.0.0` 及以上版本。若当前版本有效则跳过安装，否则直接执行修改版安装脚本：

```powershell
# Windows (PowerShell)
$env:UNITY_CLI_CHANNEL='beta'; & ([scriptblock]::Create((irm https://raw.githubusercontent.com/rocwood/unity-cli-2022-mod/main/cli/install.ps1))) -Target 1.0.0-beta.2
```

```bash
# macOS / Linux
curl -fsSL https://raw.githubusercontent.com/rocwood/unity-cli-2022-mod/main/cli/install.sh | UNITY_CLI_CHANNEL=beta UNITY_CLI_VERSION=1.0.0-beta.2 bash
```

安装后刷新当前进程的 `PATH`，或启动一个继承最新环境变量的新 shell，再执行 `unity --version`。

安装后若命令仍不可用或版本无效，报告错误并终止安装。

## 第三步：安装 Pipeline 包（Unity 2022 修改版）

编辑 `PROJECT_ROOT/Packages/manifest.json`，在 `dependencies` 中添加或更新以下依赖，保留其他内容不变：

```json
"com.unity.pipeline": "https://github.com/flu3d/com.unity.pipeline.git"
```

## 第四步：安装技能和操作规范

将仓库克隆到系统临时目录：

```shell
git clone https://github.com/flu3d/com.unity.pipeline.git "<TEMP_REPO>"
```

创建 `WORKSPACE_ROOT/.agents/skills/`（若不存在），然后：

1. 将 `<TEMP_REPO>/.claude/skills/unity-pipeline` 复制并覆盖到 `WORKSPACE_ROOT/.agents/skills/unity-pipeline`。
2. 将 `<TEMP_REPO>/UNITY-GUIDE.md` 复制并覆盖到 `WORKSPACE_ROOT/UNITY-GUIDE.md`。
3. 创建或更新 `WORKSPACE_ROOT/AGENTS.md`，确保其中包含以下引用且不重复：

   ```markdown
   进行 Unity 开发时，必须阅读并遵循 [UNITY-GUIDE.md](UNITY-GUIDE.md)。
   ```

## 第五步：验证

依次完成以下检查：

1. `unity --version` 成功，并记录实际版本。
2. `PROJECT_ROOT/Packages/manifest.json` 中的 `com.unity.pipeline` 依赖地址正确。
3. `WORKSPACE_ROOT/.agents/skills/unity-pipeline/SKILL.md` 存在，技能名为 `unity-pipeline`。
4. `WORKSPACE_ROOT/UNITY-GUIDE.md` 存在，且同目录的 `AGENTS.md` 已引用该文件。
5. 请用户自行打开 `PROJECT_ROOT` 工程，并等待包解析和编译完成。待用户确认后，执行以下检查判断是否连通：

   ```shell
   unity pipeline list
   unity command --project-path "<PROJECT_ROOT>" editor_status
   ```

## 完成报告

成功时报告：

```text
安装成功：<PROJECT_ROOT>（Unity CLI <版本>，Pipeline 已连接，技能和操作规范已安装到 <WORKSPACE_ROOT>）
```

失败时报告失败步骤和错误原因。只有全部验证通过时才报告成功。
