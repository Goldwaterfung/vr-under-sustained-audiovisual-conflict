<div align="center">

# 在高階 Ambisonics 持續視聽衝突下測量虛擬實境中的視覺捕獲效應

**VR 研究專案：空間音訊與行為分析**  
*已發表於 IEEE International Conference on Virtual Reality 2026*  
[IEEE Xplore](https://ieeexplore.ieee.org/document/11672319) | DOI: [10.1109/ICVR70658.2026.11672319](https://doi.org/10.1109/ICVR70658.2026.11672319)

![Unity](https://img.shields.io/badge/Unity-2022.3+-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-DotNet-blue?logo=csharp)
![Wwise](https://img.shields.io/badge/Wwise-Spatial%20Audio-red)
![Python](https://img.shields.io/badge/Python-3.10+-green?logo=python)

[English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

本儲存庫包含該研究論文的 Unity VR 實驗實作、原始研究資料集與資料分析腳本。*(註：本公開儲存庫不包含 Ambisonics 音訊解碼器。若您對空間音訊解碼流程感興趣，請直接與我聯繫。)*

</div>

---

想像一下，當你戴上虛擬實境頭載裝置：左側清晰地傳來一聲腳步聲或提示音，但右側卻忽然閃過一道引人注意的視覺光影。在這千鈞一髮的感官衝突瞬間，**你的大腦究竟會信任哪種感官——是耳朵聽到的，還是眼睛看到的？**

隨著空間計算與混合實境將數位圖像與物理空間融合，探索人類如何應對視聽衝突變得至關重要。本專案深入探討了當虛擬世界故意撕裂視覺與聽覺時，人類感官認知的邊界。

---

## 1. 摘要與要點 (Executive Summary)

* **驅動問題的探索：** 當虛擬實境中的視覺與聽覺線索相互矛盾時，高傳真 3D 空間音訊能否有效引導人類注意力，抑或是視覺將徹底壓制聽覺？
* **實驗構建：** 我們設計了一個 VR 實驗平台，配備 16 通道高解析度 3D 空間音訊（三階 Ambisonics），並結合解耦運動追蹤系統，能夠精確測量使用者的注視方向與手部指向方向。
* **主要發現（*視覺捕獲效應*）：** 視覺呈現出壓倒性的主導地位。當視覺誘餌放置在距離實際聲源 60°–65° 的位置時，使用者的初始空間定位判斷幾乎完全被拉向視覺目標，完全蓋過了極為清晰的 3D 音訊。
* **認知代價：** 克服視覺干擾在心理上非常耗費精力。解決這種視聽衝突使使用者的反應時間顯著延長了 **1.6 秒以上**。
* **核心啟示：** 僅憑高傳真音訊無法挽救視覺混亂或錯位的 VR 體驗。當視覺與聽覺發生衝突時，大腦會預設以視覺為主導，而代價則是犧牲反應速度、增加認知負荷並破壞沉浸感。

---

## 2. 實驗裝置與資料流程 (Experimental Apparatus & Data Pipeline)

### 研究環境
* **VR 實驗平台 (Unity 3D)：** 協調實驗條件的隨機化、試次推進以及 6DoF 解耦追蹤。
* **空間音訊渲染 (Wwise)：** 生成 16 通道三階 Ambisonics (Third-Order Ambisonics) 聽覺基準。
* **資料收集系統：** 用於同步微觀嘗試追蹤與巨觀試次摘要的客製化遙測系統。
* **統計分析 (Python)：** 用於顯著性檢定與資料視覺化的自動化流程。

<table>
  <thead>
    <tr>
      <th width="50%">空間音訊實驗室（球形揚聲器陣列）</th>
      <th width="50%">VR 實驗現場裝置</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td align="center" width="50%"><img src="images/sound-lab.jpg" alt="空間音訊實驗室" width="450"></td>
      <td align="center" width="50%"><img src="images/experiment.jpg" alt="VR 實驗現場裝置" width="450"></td>
    </tr>
  </tbody>
</table>

### 儲存庫組織結構

```text
vr-under-sustained-audiovisual-conflict/
├── Assets/
│   ├── ResearchData/                   # 原始受試者會話日誌 (P000/Session_*)
│   │   └── Participant_P000/
│   │       └── Session_YYYYMMDD_HHMMSS/
│   │           ├── trials.csv          # 巨觀試次級摘要記錄
│   │           └── trials.jsonl        # 微觀逐次嘗試軌跡記錄
│   └── Scripts/
│       ├── Experiment/                 # 實驗追蹤與日誌指標
│       │   ├── ExperimentTrackingManager.cs  # 主資料協調核心
│       │   ├── Logging/                # CsvTrialWriter, JsonlTrialWriter, ExperimentLogger
│       │   ├── Math/                   # SphericalAngles, SphericalUtil, GreatCircle
│       │   ├── Metrics/                # MetricsCalculator (AngularError, VBI, FBC)
│       │   └── Tracking/               # HeadTracker, HandPointer
│       ├── Game/                       # 試次推進與 VR 互動
│       │   ├── Managers/               # LevelManager (試次時程、燈光)
│       │   ├── Player/                 # VRPlayerController (SphereCast 射線束、觸發器輸入)
│       │   └── Target/                 # TargetManager (3種條件的生成規則)
│       ├── Nav/                        # 移動與動態聲音偏移計算
│       │   ├── Nav Loop.cs             # 不一致 60°-65° 動態聲音發射源旋轉
│       │   └── GoalMovement.cs         # 樣條曲線移動
│       └── Sound/                      # 空間音訊中間件 (Wwise) 觸發器
│           ├── DirectTrigger.cs        # Wwise 動物音訊事件發布
│           └── EnableDecode.cs         # 空間 Ambisonics 解碼開關
├── data_analysis_pipeline/
│   └── analyze_data.py                 # 資料聚合與統計繪圖流程
```

### 資料收集格式

會話自動記錄至 `Assets/ResearchData/Participant_P000/Session_<Timestamp>/`：

#### `trials.csv`
包含聚合的單次試次指標：
- `TrialID`, `Condition` (`Congruent` 協同, `Incongruent` 衝突, `AudioOnly` 純音訊)
- `Response_Time_ms`, `Trial_Success`
- `Target_Azimuth_deg`, `Target_Elevation_deg`, `Decoy_Azimuth_deg`, `Decoy_Elevation_deg`
- `Head_Azimuth_AtClick_deg`, `Hand_Azimuth_deg`, `Hand_Elevation_deg`
- `Angular_Error_deg`, `Visual_Bias_Index`, `Front_Back_Confusion`, `Head_Hand_Dissociation_deg`

#### `trials.jsonl`
包含每個試次的詳細嘗試歷史，記錄所有單獨的指向嘗試 (`AttemptsAllowed = 3`)，以擷取試次內的空間修正軌跡。

---

## 3. 科學嚴謹度與實驗範式 (Scientific Rigor & Paradigm)

在虛擬實境 (VR) 中，視覺線索通常主導空間聽覺定位（腹語效應 / Ventriloquism Effect）。本專案探討了在使用高傳真 **三階 Ambisonics (Third-Order Ambisonics)**（16 通道）渲染聽覺場景時，視覺捕獲效應是否仍然存在，並測量受試者在多次回應嘗試中如何修正空間判斷。

為了在不提前破壞衝突狀態的情況下測量視覺捕獲，本專案採用了 **解耦追蹤範式 (Decoupled Tracking Paradigm)**，受試者保持頭部指向視覺誘餌，同時透過手持 VR 控制器指標獨立回報感知到的聲音方向。

### 實驗條件

實驗由 **5 次練習試次**（協同條件）與隨後的 **60 次正式試次** 組成（每種條件 20 次試次，使用 Fisher–Yates 洗牌演算法隨機化）。

| 條件 (Condition) | 視覺線索 (Visual Cue) | 聽覺線索 (Auditory Cue) | 空間差異 (Spatial Disparity) | 燈光狀態 (Lighting State) |
| :--- | :--- | :--- | :--- | :--- |
| **Congruent (協同)** | 可見的 3D 目標 | 目標動物聲音 | $0^\circ$ (同位置) | 正常環境 (1.5 lx) |
| **Incongruent (衝突)** | 可見的誘餌網格 | 目標動物聲音 | $60^\circ \text{ 到 } 65^\circ$ 偏移 | 正常環境 (1.5 lx) |
| **Audio-only (純音訊)** | 隱藏 (渲染器關閉) | 目標動物聲音 | 不適用 (純音訊) | 環境黑暗 ($0$ lx) |

### 解耦追蹤機制
- **頭部向量 ($\theta_{\text{Head}}, \phi_{\text{Head}}$)**：從 HMD 正前方向持續採樣，作為指向視覺目標/誘餌的視覺注視方向代理。
- **手部向量 ($\theta_{\text{Hand}}, \phi_{\text{Hand}}$)**：在扳機確認瞬間從活動的 VR 控制器指向射線中擷取。
- **衝突維持**：在衝突 (Incongruent) 試次中，系統根據視覺 Agent 動態地繞玩家攝影機旋轉 Wwise 發聲源位置，保持隨機的 $60^\circ\text{--}65^\circ$ Y 軸偏角。這使得無論目標如何移動，衝突狀態都持續存在。

### 定量研究結果

- **視覺捕獲 (Visual Capture)**：衝突試次中的視覺線索將首次嘗試的角度誤差推高至中位數 $60.35^\circ$（視覺偏置指數 $\text{VBI} = 0.738$），而在協同試次中僅為 $6.90^\circ$ ($p < 0.001$)。
  * **結論：** 視覺目標在第一眼時極大地壓制了聲音定位。
- **認知開銷 (Cognitive Overhead)**：衝突試次 ($6235 \text{ ms}$) 與純音訊試次 ($6454 \text{ ms}$) 的反應時間顯著長於協同試次 ($4592 \text{ ms}$)。
  * **結論：** 抵抗視覺干擾或在沒有視覺錨點的情況下定位會顯著減緩使用者的反應速度。
- **異質修正 (Heterogeneous Correction)**：僅衝突試次產生了具有統計顯著性的首次到最終角度誤差降低（中位數從 $60.68^\circ$ 下降到 $38.17^\circ$）。
  * **結論：** 經過多次嘗試，使用者可以部分糾正錯誤並重新對齊空間判斷。
- **聽覺基準穩定性 (Auditory Baseline Stability)**：在所有條件下，前後混淆率 (Front-back confusion rate) 均低於 $< 0.3\%$。
  * **結論：** 三階 Ambisonics 提供了可靠且無前後歧義的聽覺基準，證明定位誤差源於視覺偏置，而非音訊品質低下。

![各條件首次嘗試角度定位誤差](images/1_angular_error_by_condition.png)

![各條件首次嘗試反應時間](images/3_response_time_by_condition.png)

![各條件首次與最終角度誤差對比](images/5_first_vs_final_angular_error.png)

---

## 4. 結論與複現 (Conclusion & Reproduction)

**對 VR/AR 使用者體驗設計的啟示：** 僅憑高傳真 3D 音訊不足以防止使用者在 VR 中受到視覺干擾。跨模態一致性（將視覺元素與 3D 音訊區域對齊）對於沉浸式使用者體驗至關重要。衝突或錯位的視覺元素會劫持使用者的注意力並導致嚴重的互動延遲。

**複現分析流程：**
使用 Python 生成統計分析與視覺化圖表：

```bash
python data_analysis_pipeline/analyze_data.py
```
