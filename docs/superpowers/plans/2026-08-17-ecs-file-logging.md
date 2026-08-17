# ECS Unified File Logging Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** 将 ECS 日志统一写入可配置的按日滚动文件，并安全删除超过保留天数的历史日志，同时修正现有日志级别映射错误。

**Architecture:** 保持现有 `ILog` 业务调用接口不变，在 Shared 层新增“配置归一化、log4net Appender 创建、历史文件保留策略”三个小型组件。`Log4NetLogger` 只负责把 `ILog` 调用映射到 log4net，`LogCntManageJob` 只负责定时触发文件清理，避免把文件系统规则散落到业务后台任务中。

**Tech Stack:** .NET 6/7、C#、log4net 2.0.15、xUnit、Microsoft.NET.Test.Sdk

## Global Constraints

- 所有日志级别写入同一套文件，不新增 ERROR 专用文件。
- 默认按自然日滚动，默认保留 30 天，默认单文件上限 100 MB。
- 文件启用、目录、最低级别、滚动周期、保留天数和单文件上限全部由 `globalsettings.json` 控制。
- 所有新增配置项、类、方法和非直观分支必须添加详细中文注释。
- 不改变 `ILog` 的现有公开调用方式，不修改 PLC、扫码、WMS、RCS 等业务流程。
- 历史清理只匹配 ECS 日志文件，不递归、不删除未知文件，配置关闭时不执行清理。

---

### Task 1: 建立日志行为测试基线

**Files:**
- Modify: `Ecs/Ecs_v2-master/Ecs.Test/Ecs.Test.csproj`
- Delete: `Ecs/Ecs_v2-master/Ecs.Test/Program.cs`
- Create: `Ecs/Ecs_v2-master/Ecs.Test/Logger/LogFileSettingsTests.cs`
- Create: `Ecs/Ecs_v2-master/Ecs.Test/Logger/LogFileRetentionManagerTests.cs`
- Create: `Ecs/Ecs_v2-master/Ecs.Test/Logger/LogLevelMapperTests.cs`

**Interfaces:**
- Consumes: `Shared.Config.ConfigData`、`Shared.Logger.ILogger.Enumeration.LogGrade`
- Produces: 能由 `dotnet test` 执行的日志回归测试集合

- [ ] **Step 1: 把占位控制台项目改为 xUnit 测试项目**

在 `Ecs.Test.csproj` 中移除 `OutputType=Exe`，增加 `Microsoft.NET.Test.Sdk`、`xunit`、`xunit.runner.visualstudio`，并直接引用 `../Shared/Shared.csproj`。删除只输出 Hello World 的 `Program.cs`。

- [ ] **Step 2: 写配置归一化的失败测试**

测试希望使用的 API：

```csharp
var settings = LogFileSettings.From(new ConfigData
{
    LogFileEnabled = true,
    LogDirectory = " ",
    LogMinimumLevel = "unknown",
    LogRollingPeriod = "unknown",
    LogRetentionDays = 0,
    LogMaxFileSizeMB = -1
}, baseDirectory);

Assert.Equal(Path.Combine(baseDirectory, "logs"), settings.Directory);
Assert.Equal("INFO", settings.MinimumLevel);
Assert.Equal("Day", settings.RollingPeriod);
Assert.Equal(30, settings.RetentionDays);
Assert.Equal(100, settings.MaxFileSizeMB);
```

- [ ] **Step 3: 写历史日志清理的失败测试**

使用真实临时目录创建以下文件并手工设置最后写入时间：

```text
ecs-2026-07-01.log       过期，应删除
ecs-2026-07-01.1.log     过期分片，应删除
ecs-2026-08-01.log       未过期，应保留
application.json         未知文件，应保留
other-2026-07-01.log     非 ECS 日志，应保留
```

调用：

```csharp
var deleted = LogFileRetentionManager.DeleteExpiredFiles(
    logDirectory,
    retentionDays: 30,
    now: new DateTime(2026, 8, 17, 12, 0, 0, DateTimeKind.Local),
    activeLogFilePath: Path.Combine(logDirectory, "ecs-2026-08-17.log"));
```

断言只删除两个过期 ECS 文件。另写边界测试，最后写入时间恰好等于截止时间时必须保留。

- [ ] **Step 4: 写日志级别映射的失败测试**

逐项断言 `WARN/DEBUG/INFO/FATAL/ERROR` 映射到同名 log4net Level，专门防止现有 `!=` 条件再次把 ERROR 写成 FATAL。

- [ ] **Step 5: 运行测试并确认因生产类型尚不存在而失败**

Run: `dotnet test Ecs/Ecs_v2-master/Ecs.Test/Ecs.Test.csproj -c Debug`

Expected: FAIL，错误明确指向 `LogFileSettings`、`LogFileRetentionManager`、`LogLevelMapper` 尚不存在。

- [ ] **Step 6: 提交测试基线**

```powershell
git add Ecs/Ecs_v2-master/Ecs.Test
git commit -m "test: 添加ECS文件日志行为测试"
```

---

### Task 2: 实现配置归一化和日志级别映射

**Files:**
- Modify: `Ecs/Ecs_v2-master/Shared/Config/Settings.cs`
- Create: `Ecs/Ecs_v2-master/Shared/Logger/LogByLog4Net/LogFileSettings.cs`
- Create: `Ecs/Ecs_v2-master/Shared/Logger/LogByLog4Net/LogLevelMapper.cs`
- Modify: `Ecs/Ecs_v2-master/Shared/Logger/LogByLog4Net/Log4NetLogger.cs`
- Modify: `Ecs/Ecs_v2-master/Shared/Shared.csproj`

**Interfaces:**
- Produces: `LogFileSettings.From(ConfigData, string)`、`LogLevelMapper.ToLog4NetLevel(LogGrade)`
- Consumes: Task 1 的失败测试

- [ ] **Step 1: 为 `ConfigData` 增加带详细中文 XML 注释的六个配置属性**

默认值固定为：`true`、`D:\\Log\\daer`、`INFO`、`Day`、`30`、`100`。

- [ ] **Step 2: 实现 `LogFileSettings.From`**

该方法完成目录绝对化、空目录回退、级别白名单、滚动周期白名单以及正整数回退。合法级别为 `DEBUG/INFO/WARN/ERROR/FATAL`；首版滚动周期只接受 `Day`，非法值回退 `Day`，避免配置声明支持但运行时无法兑现的周期。

- [ ] **Step 3: 实现 `LogLevelMapper` 并修正 `WriteLog`**

使用穷尽 `switch` 精确返回 log4net Level。`WriteLog` 通过 `log.Logger.Log` 写入映射后的级别，保留原有方法签名和调用点。

- [ ] **Step 4: 为测试项目开放必要的内部类型**

在 Shared 项目增加 `InternalsVisibleTo("Ecs.Test")`，仅开放测试所需内部组件，不扩大业务公开 API。

- [ ] **Step 5: 运行聚焦测试**

Run: `dotnet test Ecs/Ecs_v2-master/Ecs.Test/Ecs.Test.csproj -c Debug --filter "FullyQualifiedName~LogFileSettingsTests|FullyQualifiedName~LogLevelMapperTests"`

Expected: PASS。

- [ ] **Step 6: 提交配置和级别修正**

```powershell
git add Ecs/Ecs_v2-master/Shared Ecs/Ecs_v2-master/Ecs.Test
git commit -m "feat: 增加可配置日志参数并修正日志级别"
```

---

### Task 3: 实现按日滚动的单一文件日志

**Files:**
- Create: `Ecs/Ecs_v2-master/Shared/Logger/LogByLog4Net/Log4NetFileConfigurator.cs`
- Modify: `Ecs/Ecs_v2-master/Shared/Logger/LogByLog4Net/Log4NetLogger.cs`
- Create: `Ecs/Ecs_v2-master/Ecs.Test/Logger/Log4NetFileConfiguratorTests.cs`

**Interfaces:**
- Consumes: `LogFileSettings`
- Produces: `Log4NetFileConfigurator.Configure(LogFileSettings)`，返回当前日志文件基准路径供清理任务避让

- [ ] **Step 1: 写真实文件输出的失败测试**

在临时目录启用日志，配置最低级别为 INFO，通过独立 log4net Repository 写入一条 INFO 和一条 ERROR；断言二者位于同一个 `ecs-yyyy-MM-dd.log` 文件中。另测 `Enabled=false` 时不创建文件。

- [ ] **Step 2: 运行聚焦测试并确认失败**

Run: `dotnet test Ecs/Ecs_v2-master/Ecs.Test/Ecs.Test.csproj -c Debug --filter FullyQualifiedName~Log4NetFileConfiguratorTests`

Expected: FAIL，原因是配置器尚不存在。

- [ ] **Step 3: 实现文件 Appender 配置器**

程序化创建唯一的 `RollingFileAppender`：日期模式为 `yyyy-MM-dd'.log'`，滚动模式为 Composite，文件大小使用 `LogMaxFileSizeMB`，阈值使用 `LogMinimumLevel`，布局使用：

```text
%date{yyyy-MM-dd HH:mm:ss.fff} [%thread] %-5level %logger - %message%newline
```

目录创建、UTF-8 编码、同日分片命名以及关闭文件日志的原因均写详细中文注释。

- [ ] **Step 4: 让 `Log4NetLogger` 使用配置器**

移除对固定 XML 参数的运行时依赖，但保留 `ILog` 注册和所有业务调用方式。静态初始化失败时不得抛出导致 ECS 启动失败的异常。

- [ ] **Step 5: 运行聚焦测试和全部日志测试**

Run: `dotnet test Ecs/Ecs_v2-master/Ecs.Test/Ecs.Test.csproj -c Debug --filter FullyQualifiedName~Logger`

Expected: PASS。

- [ ] **Step 6: 提交按日滚动实现**

```powershell
git add Ecs/Ecs_v2-master/Shared Ecs/Ecs_v2-master/Ecs.Test
git commit -m "feat: 实现ECS按日滚动统一日志文件"
```

---

### Task 4: 实现 30 天安全清理并接入后台任务

**Files:**
- Create: `Ecs/Ecs_v2-master/Shared/Logger/LogByLog4Net/LogFileRetentionManager.cs`
- Modify: `Ecs/Ecs_v2-master/Ecs.BgJob/LogCntManageJob.cs`
- Modify: `Ecs/Ecs_v2-master/Shared/Logger/LogByLog4Net/Log4NetLogger.cs`

**Interfaces:**
- Consumes: `LogFileSettings.RetentionDays`、当前活动日志路径
- Produces: `LogFileRetentionManager.DeleteExpiredFiles(string, int, DateTime, string?) : int`

- [ ] **Step 1: 实现最小保留策略使 Task 1 测试通过**

使用非递归枚举和严格正则 `^ecs-\d{4}-\d{2}-\d{2}(?:\.\d+)?\.log$`；比较完整规范化路径避开活动文件；只在 `LastWriteTime < cutoff` 时删除。单文件失败时通过回调报告并继续处理。

- [ ] **Step 2: 运行保留策略测试**

Run: `dotnet test Ecs/Ecs_v2-master/Ecs.Test/Ecs.Test.csproj -c Debug --filter FullyQualifiedName~LogFileRetentionManagerTests`

Expected: PASS。

- [ ] **Step 3: 接入 `LogCntManageJob`**

当 `LogFileEnabled=false` 时直接跳过；否则使用归一化配置清理。保留现有定时器生命周期，清理异常只记录日志。删除原先对 Log4Net 无效的 `DeleteLogItems(LogMaxVolume)` 文件清理假设，但不改变 MySQL Logger 的接口实现。

- [ ] **Step 4: 运行全部测试**

Run: `dotnet test Ecs/Ecs_v2-master/Ecs.Test/Ecs.Test.csproj -c Debug`

Expected: PASS，0 failed。

- [ ] **Step 5: 提交保留策略**

```powershell
git add Ecs/Ecs_v2-master/Shared Ecs/Ecs_v2-master/Ecs.BgJob Ecs/Ecs_v2-master/Ecs.Test
git commit -m "feat: 自动清理超过保留期的ECS日志"
```

---

### Task 5: 写入配置、清理遗留配置并完成验证

**Files:**
- Modify: `Ecs/Ecs_v2-master/Shared/ConfigFiles/globalsettings.json`
- Modify: `Ecs/Ecs_v2-master/Shared/Shared.csproj`
- Modify or remove: `Ecs/Ecs_v2-master/Shared/ConfigFiles/log4net.config`

**Interfaces:**
- Consumes: Tasks 2-4 的全部实现
- Produces: 部署时可直接修改的中文注释配置

- [ ] **Step 1: 在 `globalsettings.json` 增加生产默认配置**

每个字段前添加详细中文注释，明确开关影响、路径解析规则、级别合法值、一天一份、保留天数单位和文件大小单位。

- [ ] **Step 2: 清理固定 XML 配置依赖**

如果程序化配置已完全替代 `log4net.config`，停止将该文件复制到输出目录，并移除该遗留文件，避免运维误改无效配置。确认所有有效参数只存在于 `globalsettings.json`。

- [ ] **Step 3: 验证配置文件能够被 .NET Configuration 解析**

Run: `dotnet test Ecs/Ecs_v2-master/Ecs.Test/Ecs.Test.csproj -c Debug`

Expected: PASS。

- [ ] **Step 4: 构建 ECS 解决方案**

Run: `dotnet build Ecs/Ecs_v2-master/Ecs.sln -c Debug`

Expected: Build succeeded，0 errors。

- [ ] **Step 5: 检查注释和差异范围**

检查所有新增配置属性、类型、公开/内部方法和文件删除规则均有中文说明；运行 `git diff --check`，确认没有修改 PLC、扫码、WMS、RCS 业务文件。

- [ ] **Step 6: 提交最终配置**

```powershell
git add Ecs/Ecs_v2-master/Shared Ecs/Ecs_v2-master/Ecs.Test
git commit -m "chore: 配置ECS日志保留策略"
```

