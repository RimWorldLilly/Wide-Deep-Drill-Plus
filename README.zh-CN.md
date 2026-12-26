# Wide Deep Drill Plus

这是一个面向 **RimWorld 1.7** 的 Wide Deep Drill 扩展模组。

本模组扩展原版手动深层钻机（`GuangJueDeepDrill`）和自动深层钻机（`GuangJueDeepDrill_Auto`）。可以在 **选项 > 模组设置 > Wide Deep Drill Plus** 中调整钻机的占地、外观和工作参数。

## 功能

- 分别设置手动和自动钻机的实际占地尺寸与图形显示尺寸。
- 设置手动钻机工作者交互格的 X/Z 偏移。
- 从游戏实际注册的 `TerrainAffordanceDef` 列表中选择两种钻机使用的地形要求。
- 分别决定手动和自动钻机是否忽略建筑子结构上方的放置限制。
- 设置手动钻机工作速度倍率和自动钻机每 tick 的工作量。
- 关闭某项覆盖后，会恢复本模组修改前保存的原始 Def 值。设置保存在模组设置中，并在游戏内立即生效。

## 模组设置

### 手动深层钻机

| 选项 | 说明 | 默认值 |
|---|---|---:|
| 覆盖占地尺寸 | 修改建筑实际占地，分别设置 X 和 Z。 | 开启，1×1 |
| 覆盖图形尺寸 | 修改图形的 X/Z 显示尺寸。 | 开启，1×1 |
| 覆盖交互格 | 修改工作者交互格的 X/Z 偏移。 | 开启，(0, -1) |
| 忽略子结构放置限制 | 仅对此钻机跳过原版 `PlaceWorker_InvalidOverSubstructure` 检查。 | 开启 |

### 自动深层钻机

| 选项 | 说明 | 默认值 |
|---|---|---:|
| 覆盖占地尺寸 | 修改建筑实际占地，分别设置 X 和 Z。 | 开启，1×1 |
| 覆盖图形尺寸 | 修改图形的 X/Z 显示尺寸。 | 开启，1×1 |
| 忽略子结构放置限制 | 仅对此钻机跳过原版 `PlaceWorker_InvalidOverSubstructure` 检查。 | 开启 |

### 通用设置

| 选项 | 说明 | 默认值 |
|---|---|---:|
| 覆盖地形要求 | 从游戏注册的地形允许定义中选择，并应用于两种钻机。 | 开启，Walkable |
| 覆盖工作速度 | 覆盖 Wide Deep Drill 原有的工作速度倍率；关闭时使用原版设置。 | 开启，1.0 倍 |
| 覆盖自动钻机每 tick 工作量 | 修改自动钻机的 `workPerTick`；关闭时使用原始 Def 值。 | 开启，1 |
| 恢复默认值 | 将 Plus 设置恢复到此前 Plus 版本的默认行为。 | 按钮 |

**数值范围**

- 占地 X/Z：1–20 格
- 图形尺寸 X/Z：0.1–20
- 交互格 X/Z 偏移：-10–10
- 工作速度倍率：0.2–500 倍
- 自动钻机每 tick 工作量：1–60,000

关闭某个覆盖选项后，相应属性会恢复到原始 Def 值。地形选择列表来自游戏中注册的定义，因此其他模组添加的地形允许定义也可以选择。

## 原版钻机设置窗口

原版 Wide Deep Drill 设置窗口仍然可用。原版的深层资源开采允许/禁止列表保留在原窗口中，并以滚动列表显示。Plus 的工作速度和自动钻机每 tick 工作量也可以在该窗口调整。

## 应用与保存

- 在模组设置中更改后，会立即应用到 Def。
- 修改图形显示尺寸时会清除对应的缓存图形，并按新尺寸重新生成。
- 设置保存在本模组的 Mod Settings 中，不保存在单独的存档里。
- 游戏启动并完成 Def 加载后，会将已保存的选项重新应用到钻机；数字输入框也会根据已加载的设置值初始化。
- 已建造的钻机会通过共享 Def 数据读取相关属性；更改占地尺寸也会影响之后的放置和建筑尺寸判定。

## 依赖

- RimWorld 1.7
- Harmony 3.0
- [Wide Deep Drill](https://steamcommunity.com/sharedfiles/filedetails/?id=3628875027)（PackageId：`Natsuki.guangjue.deepdrill`）

## 安装与构建

将模组放入 `RimWorld/Mods/Wide-Deep-Drill-Plus` 并启用依赖项。在仓库根目录运行 `Build.bat`，它会构建 `Source/WideDeepDrillPlus.csproj`，并将 DLL 输出到 `1.7/Assemblies/WideDeepDrillPlus.dll`。

- C# 源码：`Source/WideDeepDrillPlus.cs`
- 项目文件：`Source/WideDeepDrillPlus.csproj`
- 补丁：通过运行时 Def 修改和 Harmony 补丁实现，不再使用 XML Def 补丁。

## 原始模组与致谢

本扩展针对時穂制作的 [Wide Deep Drill](https://steamcommunity.com/sharedfiles/filedetails/?id=3628875027)。它扩展原版钻机并保留原版按资源启用/禁用的功能，不会替换这些功能。
