<div align="center">

# 在高阶 Ambisonics 持续视听冲突下测量虚拟现实中的视觉捕获效应

**VR 研究项目：空间音频与行为分析**  
*已发表于 IEEE International Conference on Virtual Reality 2026*  
[IEEE Xplore](https://ieeexplore.ieee.org/document/11672319) | DOI: [10.1109/ICVR70658.2026.11672319](https://doi.org/10.1109/ICVR70658.2026.11672319)

![Unity](https://img.shields.io/badge/Unity-2022.3+-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-DotNet-blue?logo=csharp)
![Wwise](https://img.shields.io/badge/Wwise-Spatial%20Audio-red)
![Python](https://img.shields.io/badge/Python-3.10+-green?logo=python)

[English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

本仓库包含该研究论文的 Unity VR 实验实现、原始研究数据集和数据分析脚本。*(注：本公开仓库不包含 Ambisonics 音频解码器。如果您对空间音频解码流水线感兴趣，请直接与我联系。)*

</div>

---

想象一下，当你戴上虚拟现实头显：左侧清晰地传来一声脚步声或提示音，但右侧却忽然闪过一道引人注意的视觉光影。在这千钧一发的感官冲突瞬间，**你的大脑究竟会信任哪种感官——是耳朵听到的，还是眼睛看到的？**

随着空间计算与混合现实将数字图像与物理空间融合，探索人类如何应对视听冲突变得至关重要。本项目深入探讨了当虚拟世界故意撕裂视觉与听觉时，人类感官认知的边界。

---

## 1. 摘要与要点 (Executive Summary)

* **驱动问题的探索：** 当虚拟现实中的视觉与听觉线索相互矛盾时，高保真 3D 空间音频能否有效引导人类注意力，抑或是视觉将彻底压制听觉？
* **实验构建：** 我们设计了一个 VR 实验平台，配备 16 通道高清晰度 3D 空间音频（三阶 Ambisonics），并结合解耦运动追踪系统，能够精确测量用户的注视方向与手部指向方向。
* **主要发现（*视觉捕获效应*）：** 视觉呈现出压倒性的主导地位。当视觉诱饵放置在距离实际声源 60°–65° 的位置时，用户的初始空间定位判断几乎完全被拉向视觉目标，完全盖过了极为清晰的 3D 音频。
* **认知代价：** 克服视觉干扰在心理上非常耗费精力。解决这种视听冲突使用户的反应时间显著延长了 **1.6 秒以上**。
* **核心启示：** 仅凭高保真音频无法挽救视觉混乱或错位的 VR 体验。当视觉与听觉发生冲突时，大脑会默认以视觉为主导，而代价则是牺牲反应速度、增加认知负荷并破坏沉浸感。

---

## 2. 实验装置与数据流水线 (Experimental Apparatus & Data Pipeline)

### 研究环境
* **VR 实验平台 (Unity 3D)：** 协调实验条件的随机化、试次推进以及 6DoF 解耦追踪。
* **空间音频渲染 (Wwise)：** 生成 16 通道三阶 Ambisonics (Third-Order Ambisonics) 听觉基线。
* **数据收集系统：** 用于同步微观尝试追踪与宏观试次摘要的定制遥测系统。
* **统计分析 (Python)：** 用于显著性检验和数据可视化的自动化流水线。

<table>
  <thead>
    <tr>
      <th width="50%">空间音频实验室（球形扬声器阵列）</th>
      <th width="50%">VR 实验现场装置</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td align="center" width="50%"><img src="images/sound-lab.jpg" alt="空间音频实验室" width="450"></td>
      <td align="center" width="50%"><img src="images/experiment.jpg" alt="VR 实验现场装置" width="450"></td>
    </tr>
  </tbody>
</table>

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

![各条件首次尝试角度定位误差](images/1_angular_error_by_condition.png)

![各条件首次尝试反应时间](images/3_response_time_by_condition.png)

![各条件首次与最终角度误差对比](images/5_first_vs_final_angular_error.png)

---

## 4. 结论与复现 (Conclusion & Reproduction)

**对 VR/AR 用户体验设计的启发：** 仅凭高保真 3D 音频不足以防止用户在 VR 中受到视觉干扰。跨模态一致性（将视觉元素与 3D 音频区域对齐）对于沉浸式用户体验至关重要。冲突或错位的视觉元素会劫持用户的注意力并导致严重的交互延迟。

**复现分析流水线：**
使用 Python 生成统计分析和可视化图表：

```bash
python data_analysis_pipeline/analyze_data.py
```
