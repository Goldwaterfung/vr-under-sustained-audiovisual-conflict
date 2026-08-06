# 在高阶 Ambisonics 持续视听冲突下测量虚拟现实中的视觉捕获效应

**VR 研究项目：空间音频与行为分析**  
*已被 IEEE International Conference on Virtual Reality 2026 接收*

![Unity](https://img.shields.io/badge/Unity-2022.3+-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-DotNet-blue?logo=csharp)
![Wwise](https://img.shields.io/badge/Wwise-Spatial%20Audio-red)
![Python](https://img.shields.io/badge/Python-3.10+-green?logo=python)

[English](file:///Users/goldenfung/Documents/vr-under-sustained-audiovisual-conflict/README.md) | [简体中文](file:///Users/goldenfung/Documents/vr-under-sustained-audiovisual-conflict/README.zh-CN.md) | [繁體中文](file:///Users/goldenfung/Documents/vr-under-sustained-audiovisual-conflict/README.zh-TW.md) | [日本語](file:///Users/goldenfung/Documents/vr-under-sustained-audiovisual-conflict/README.ja.md) | [한국어](file:///Users/goldenfung/Documents/vr-under-sustained-audiovisual-conflict/README.ko.md)

本仓库包含该研究论文的 Unity VR 实验实现、原始研究数据集和数据分析脚本。*(注：本公开仓库不包含 Ambisonics 音频解码器。如果您对空间音频解码流水线感兴趣，请直接与我联系。)*

---

## 1. 摘要与要点 (Executive Summary)

* **研究动机：** 空间世界不再局限于物理世界。随着智能眼镜和混合现实硬件变得越来越轻便，我们将生活在一个可以被数字设计的数字空间世界中。
* **核心问题：** 在虚拟现实中，如果你左侧听到声音，右侧看到干扰物，你的大脑会信任哪种感官？
* **研究构建：** 一个定制的 VR 实验平台，配备 16 通道高清晰度 3D 音频和解耦追踪系统，可精确测量用户的视线注视方向与手部指向方向。
* **主要发现：** 视觉极大地主导了听觉定位。当视觉诱饵放置在距离实际声源 60–65 度位置时，用户的初始空间判断几乎完全被拉向视觉目标，完全压制了清晰的 3D 音频。
* **认知代价：** 克服视觉干扰在心理上非常耗费精力，导致用户的反应时间延长超过 1.6 秒。
* **实践启示：** VR 开发者不能仅依靠高保真音频来引导用户。如果视觉效果混乱或错位，大脑将默认以视觉为主导，从而破坏沉浸感。

---

## 2. 实验装置与数据流水线 (Experimental Apparatus & Data Pipeline)

### 研究环境
* **VR 实验平台 (Unity 3D)：** 协调实验条件的随机化、试次推进以及 6DoF 解耦追踪。
* **空间音频渲染 (Wwise)：** 生成 16 通道三阶 Ambisonics (Third-Order Ambisonics) 听觉基线。
* **数据收集系统：** 用于同步微观尝试追踪与宏观试次摘要的定制遥测系统。
* **统计分析 (Python)：** 用于显著性检验和数据可视化的自动化流水线。

### 仓库组织结构

```text
vr-under-sustained-audiovisual-conflict/
├── Assets/
│   ├── ResearchData/                   # 原始受试者会话日志 (P000/Session_*)
│   │   └── Participant_P000/
│   │       └── Session_YYYYMMDD_HHMMSS/
│   │           ├── trials.csv          # 宏观试次级摘要记录
│   │           └── trials.jsonl        # 微观逐次尝试轨迹记录
│   └── Scripts/
│       ├── Experiment/                 # 实验追踪与日志指标
│       │   ├── ExperimentTrackingManager.cs  # 主数据协调核心
│       │   ├── Logging/                # CsvTrialWriter, JsonlTrialWriter, ExperimentLogger
│       │   ├── Math/                   # SphericalAngles, SphericalUtil, GreatCircle
│       │   ├── Metrics/                # MetricsCalculator (AngularError, VBI, FBC)
│       │   └── Tracking/               # HeadTracker, HandPointer
│       ├── Game/                       # 试次推进与 VR 交互
│       │   ├── Managers/               # LevelManager (试次计划、灯光)
│       │   ├── Player/                 # VRPlayerController (SphereCast 射线束、触发器输入)
│       │   └── Target/                 # TargetManager (3种条件的生成规则)
│       ├── Nav/                        # 移动与动态声音偏移计算
│       │   ├── Nav Loop.cs             # 不一致 60°-65° 动态声音发射源旋转
│       │   └── GoalMovement.cs         # 样条曲线移动
│       └── Sound/                      # 空间音频中间件 (Wwise) 触发器
│           ├── DirectTrigger.cs        # Wwise 动物音频事件发布
│           └── EnableDecode.cs         # 空间 Ambisonics 解码开关
├── data_analysis_pipeline/
│   └── analyze_data.py                 # 数据聚合与统计绘图流水线
```

### 数据收集格式

会话自动记录到 `Assets/ResearchData/Participant_P000/Session_<Timestamp>/`：

#### `trials.csv`
包含聚合的单次试次指标：
- `TrialID`, `Condition` (`Congruent` 协同, `Incongruent` 冲突, `AudioOnly` 纯音频)
- `Response_Time_ms`, `Trial_Success`
- `Target_Azimuth_deg`, `Target_Elevation_deg`, `Decoy_Azimuth_deg`, `Decoy_Elevation_deg`
- `Head_Azimuth_AtClick_deg`, `Hand_Azimuth_deg`, `Hand_Elevation_deg`
- `Angular_Error_deg`, `Visual_Bias_Index`, `Front_Back_Confusion`, `Head_Hand_Dissociation_deg`

#### `trials.jsonl`
包含每个试次的详细尝试历史，记录所有单独的指向尝试 (`AttemptsAllowed = 3`)，以捕捉试次内的空间修正轨迹。

---

## 3. 科学严谨度与实验范式 (Scientific Rigor & Paradigm)

在虚拟现实 (VR) 中，视觉线索通常主导空间听觉定位（腹语效应 / Ventriloquism Effect）。本项目探讨了在使用高保真 **三阶 Ambisonics (Third-Order Ambisonics)**（16 通道）渲染听觉场景时，视觉捕获效应是否仍然存在，并测量受试者在多次响应尝试中如何修正空间判断。

为了在不提前破坏冲突状态的情况下测量视觉捕获，本项目采用了 **解耦追踪范式 (Decoupled Tracking Paradigm)**，受试者保持头部指向视觉诱饵，同时通过手持 VR 控制器指针独立报告感知的声音方向。

### 实验条件

实验由 **5 次练习试次**（协同条件）和随后的 **60 次正式试次** 组成（每种条件 20 次试次，使用 Fisher–Yates 洗牌算法随机化）。

| 条件 (Condition) | 视觉线索 (Visual Cue) | 听觉线索 (Auditory Cue) | 空间差异 (Spatial Disparity) | 灯光状态 (Lighting State) |
| :--- | :--- | :--- | :--- | :--- |
| **Congruent (协同)** | 可见的 3D 目标 | 目标动物声音 | $0^\circ$ (同位置) | 正常环境 (1.5 lx) |
| **Incongruent (冲突)** | 可见的诱饵网格 | 目标动物声音 | $60^\circ \text{ 到 } 65^\circ$ 偏移 | 正常环境 (1.5 lx) |
| **Audio-only (纯音频)** | 隐藏 (渲染器关闭) | 目标动物声音 | 不适用 (纯音频) | 环境黑暗 ($0$ lx) |

### 解耦追踪机制
- **头部向量 ($\theta_{\text{Head}}, \phi_{\text{Head}}$)**：从 HMD 正前方向持续采样，作为指向视觉目标/诱饵的视觉注视方向代理。
- **手部向量 ($\theta_{\text{Hand}}, \phi_{\text{Hand}}$)**：在扳机确认瞬间从活动的 VR 控制器指向射线中获取。
- **冲突维持**：在冲突 (Incongruent) 试次中，系统根据视觉 Agent 动态地绕玩家摄像机旋转 Wwise 发声源位置，保持随机的 $60^\circ\text{--}65^\circ$ Y 轴偏角。这使得无论目标如何移动，冲突状态都持续存在。

### 定量研究结果

- **视觉捕获 (Visual Capture)**：冲突试次中的视觉线索将首次尝试的角度误差推高至中位数 $60.35^\circ$（视觉偏置指数 $\text{VBI} = 0.738$），而在协同试次中仅为 $6.90^\circ$ ($p < 0.001$)。
  * **结论：** 视觉目标在第一眼时极大地压制了声音定位。
- **认知开销 (Cognitive Overhead)**：冲突试次 ($6235 \text{ ms}$) 和纯音频试次 ($6454 \text{ ms}$) 的反应时间显著长于协同试次 ($4592 \text{ ms}$)。
  * **结论：** 抵抗视觉干扰或在没有视觉锚点的情况下定位会显著减缓用户的反应速度。
- **异质修正 (Heterogeneous Correction)**：仅冲突试次产生了具有统计显著性的首次到最终角度误差降低（中位数从 $60.68^\circ$ 下降到 $38.17^\circ$）。
  * **结论：** 经过多次尝试，用户可以部分纠正错误并重新对齐空间判断。
- **听觉基线稳定性 (Auditory Baseline Stability)**：在所有条件下，前后混淆率 (Front-back confusion rate) 均低于 $< 0.3\%$。
  * **结论：** 三阶 Ambisonics 提供了可靠且无前后歧义的听觉基线，证明定位误差源于视觉偏置，而非音频质量低下。

---

## 4. 结论与复现 (Conclusion & Reproduction)

**对 VR/AR 用户体验设计的启发：** 仅凭高保真 3D 音频不足以防止用户在 VR 中受到视觉干扰。跨模态一致性（将视觉元素与 3D 音频区域对齐）对于沉浸式用户体验至关重要。冲突或错位的视觉元素会劫持用户的注意力并导致严重的交互延迟。

**复现分析流水线：**
使用 Python 生成统计分析和可视化图表：

```bash
python data_analysis_pipeline/analyze_data.py
```
