<div align="center">

# 3次アンビソニックスを用いた持続的な視聴覚競合下におけるVR内の視覚捕獲（ビジュアルキャプチャ）の計測

**VR研究プロジェクト：立体音響と行動分析**  
*IEEE International Conference on Virtual Reality 2026 掲載*  
[IEEE Xplore](https://ieeexplore.ieee.org/document/11672319) | DOI: [10.1109/ICVR70658.2026.11672319](https://doi.org/10.1109/ICVR70658.2026.11672319)

![Unity](https://img.shields.io/badge/Unity-2022.3+-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-DotNet-blue?logo=csharp)
![Wwise](https://img.shields.io/badge/Wwise-Spatial%20Audio-red)
![Python](https://img.shields.io/badge/Python-3.10+-green?logo=python)

[English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

本リポジトリには、研究論文に対応する Unity VR 実験の実装、生の研究データセット、およびデータ分析スクリプトが含まれています。*(注: Ambisonics オーディオデコーダーはこの公開リポジトリには含まれていません。立体音響デコーディングパイプラインに関心がある場合は、直接ご連絡ください。)*

</div>

---

バーチャルリアリティの世界に足を踏み入れた瞬間を想像してみてください。左側から確かな足音が聞こえる一方で、右側で魅惑的な光がフラッシュします。そのわずか一瞬の感覚の葛藤において、**あなたの脳はどちらの感覚を信頼するでしょうか——耳で聞こえたものか、それとも目で見たものか？**

空間コンピューティングや複合現実（MR）がデジタルグラフィックスと物理空間を融合させるにつれ、人間が感覚の競合をどのように処理するかを理解することが極めて重要になっています。本プロジェクトは、バーチャル世界が意図的に視覚と聴覚を引き裂いたとき、人間の知覚の境界がどこにあるかを追及したものです。

---

## 1. エグゼクティブサマリー (Executive Summary)

* **研究を駆動する問い:** VR内で視覚と聴覚のヒントが矛盾するとき、高精度な3D立体音響は人間の注意を効果的に誘導できるのか、それとも視覚が聴覚を完全に上書きしてしまうのか？
* **実験システムの構築:** 16チャンネルの高解像度3D立体音響（3次アンビソニックス）と、ユーザーの「注視方向」と「手指のポインティング方向」を精密に分離測定するデカップル型運動トラッキングシステムを備えたVR実験プラットフォームを設計しました。
* **主な発見（*ビジュアルキャプチャ / 視覚捕獲*）:** 視覚が圧倒的に優位に立ちます。実際の音源から60°〜65°離れた位置に視覚的なおとり（デコイ）が配置されると、どれほどクリアな3Dオーディオが再生されていても、ユーザーの初期の空間判断はほぼ完全に視覚オブジェクトへと引き寄せられます。
* **認知的なコスト:** 視覚的な妨害に抗うことは精神的に大きな負担となります。この視聴覚の対立を解消しようとすることで、ユーザーの反応時間は **1.6秒以上** 有意に遅延しました。
* **開発への核心的示唆:** 高品質なオーディオ単体では、視覚的に混乱した、またはズレのあるVR体験を救うことはできません。視覚と聴覚が衝突したとき、人間の脳は速度、認知負荷、そして没入感を犠牲にしてデフォルトで視覚を優先します。

---

## 2. 実験装置およびデータパイプライン (Experimental Apparatus & Data Pipeline)

### 研究環境
* **VR 実験プラットフォーム (Unity 3D):** 条件のランダム化、トライアルの進行、および 6DoF デカップルトラッキングを制御。
* **立体音響レンダリング (Wwise):** 16 チャンネルの 3 次アンビソニックス (Third-Order Ambisonics) 聴覚ベースラインを生成。
* **データ収集システム:** マイクロ試行トラッキングとマクロ試行サマリーを同期記録するカスタムテレメトリ。
* **統計解析 (Python):** 有意差検定とデータ可視化のための自動化パイプライン。

<table>
  <thead>
    <tr>
      <th width="50%">立体音響ラボ（球体スピーカードーム）</th>
      <th width="50%">VR 実験セットアップ</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td align="center" width="50%"><img src="images/sound-lab.jpg" alt="立体音響ラボ" width="450"></td>
      <td align="center" width="50%"><img src="images/experiment.jpg" alt="VR 実験セットアップ" width="450"></td>
    </tr>
  </tbody>
</table>

### リポジトリ構成

```text
vr-under-sustained-audiovisual-conflict/
├── Assets/
│   ├── ResearchData/                   # 生の参加者セッションログ (P000/Session_*)
│   │   └── Participant_P000/
│   │       └── Session_YYYYMMDD_HHMMSS/
│   │           ├── trials.csv          # マクロな試行レベルのサマリー記録
│   │           └── trials.jsonl        # マイクロな試行ごとの軌跡記録
│   └── Scripts/
│       ├── Experiment/                 # 実験トラッキングおよびログ指標
│       │   ├── ExperimentTrackingManager.cs  # メインデータ調整ハブ
│       │   ├── Logging/                # CsvTrialWriter, JsonlTrialWriter, ExperimentLogger
│       │   ├── Math/                   # SphericalAngles, SphericalUtil, GreatCircle
│       │   ├── Metrics/                # MetricsCalculator (AngularError, VBI, FBC)
│       │   └── Tracking/               # HeadTracker, HandPointer
│       ├── Game/                       # トライアル進行と VR インタラクション
│       │   ├── Managers/               # LevelManager (試行スケジュール、照明)
│       │   ├── Player/                 # VRPlayerController (SphereCast レーザービーム、トリガー入力)
│       │   └── Target/                 # TargetManager (3条件の生成ルール)
│       ├── Nav/                        # 移動と動的サウンドオフセット計算
│       │   ├── Nav Loop.cs             # 非一致 60°-65° 動的音源回転
│       │   └── GoalMovement.cs         # スプライン移動
│       └── Sound/                      # 立体音響ミドルウェア (Wwise) トリガー
│           ├── DirectTrigger.cs        # Wwise 動物オーディオイベント発行
│           └── EnableDecode.cs         # 空間 Ambisonics デコード切替
├── data_analysis_pipeline/
│   └── analyze_data.py                 # データ集計および統計プロットパイプライン
```

### データ収集フォーマット

セッションは `Assets/ResearchData/Participant_P000/Session_<Timestamp>/` に自動的に保存されます。

#### `trials.csv`
集計された 1 トライアルごとの指標が含まれます:
- `TrialID`, `Condition` (`Congruent` 一致, `Incongruent` 不一致, `AudioOnly` 音声のみ)
- `Response_Time_ms`, `Trial_Success`
- `Target_Azimuth_deg`, `Target_Elevation_deg`, `Decoy_Azimuth_deg`, `Decoy_Elevation_deg`
- `Head_Azimuth_AtClick_deg`, `Hand_Azimuth_deg`, `Hand_Elevation_deg`
- `Angular_Error_deg`, `Visual_Bias_Index`, `Front_Back_Confusion`, `Head_Hand_Dissociation_deg`

#### `trials.jsonl`
各試行の詳細な試行履歴が含まれ、個々の指向試行 (`AttemptsAllowed = 3`) をすべて記録して、試行内の空間修正軌跡をキャプチャします。

---

## 3. 科学的厳密性と実験パラダイム (Scientific Rigor & Paradigm)

バーチャルリアリティ（VR）において、視覚キューはしばしば空間的な音響定位を支配します（腹話術効果 / Ventriloquism Effect）。本プロジェクトでは、高精度な **3次アンビソニックス (Third-Order Ambisonics)**（16 チャンネル）を用いて音響空間をレンダリングした場合でも視覚捕獲（ビジュアルキャプチャ）が維持されるかを検証し、被験者が複数回の回答試行を通じて空間判断をどのように修正するかを測定します。

競合状態を時期尚早に解消させることなく捕獲効果を測定するため、本プロジェクトでは **デカップルトラッキング・パラダイム (Decoupled Tracking Paradigm)** を実装しています。被験者は視覚的デコイ（おとり）に頭部方向を向けつつ、手元の VR コントローラーポインターを介して知覚した音の方向を独立して報告します。

### 実験条件

実験は **5 回の練習試行**（一致条件）とそれに続く **60 回の本試行**（各条件 20 試行、Fisher–Yates シャッフルによるランダム化）で構成されています。

| 条件 (Condition) | 視覚キュー (Visual Cue) | 聴覚キュー (Auditory Cue) | 空間的乖離 (Spatial Disparity) | 照明状態 (Lighting State) |
| :--- | :--- | :--- | :--- | :--- |
| **Congruent (一致)** | 可視 3D ターゲット | ターゲット動物音 | $0^\circ$ (同一位置) | 通常環境 (1.5 lx) |
| **Incongruent (不一致)** | 可視デコイメッシュ | ターゲット動物音 | $60^\circ \text{ 〜 } 65^\circ$ オフセット | 通常環境 (1.5 lx) |
| **Audio-only (音声のみ)** | 非表示 (レンダラー OFF) | ターゲット動物音 | N/A (純粋オーディオ) | 暗闇環境 ($0$ lx) |

### デカップルトラッキングの仕組み
- **頭部ベクトル ($\theta_{\text{Head}}, \phi_{\text{Head}}$)**: HMD の正面方向から連続サンプリングされ、視覚ターゲット/デコイへの視線方向の代理指標となります。
- **手部ベクトル ($\theta_{\text{Hand}}, \phi_{\text{Hand}}$)**: トリガー確定の瞬間におけるアクティブな VR コントローラーのポインティングビームから取得されます。
- **競合の維持**: 不一致 (Incongruent) 試次では、システムが視覚エージェントに対してプレイヤーカメラの周囲で Wwise 音源位置を動的に回転させ、ランダムな $60^\circ\text{--}65^\circ$ の Y 軸角度を維持します。これによりターゲットが移動しても競合が維持されます。

### 定量的発見

- **視覚捕獲 (Visual Capture)**: 不一致な視覚キューは、初回試行の角度誤差を中央値 $60.35^\circ$（視覚バイアス指数 $\text{VBI} = 0.738$）まで上昇させました（一致試行の $6.90^\circ$ と比較して $p < 0.001$）。
  * **要点:** 視覚ターゲットは第一印象で音の定位を強く圧倒します。
- **認知オーバーヘッド (Cognitive Overhead)**: 反応時間は、不一致試行 ($6235 \text{ ms}$) および音声のみ試行 ($6454 \text{ ms}$) の方が、一致試行 ($4592 \text{ ms}$) よりも有意に長くなりました。
  * **要点:** 視覚的妨害に抵抗したり、視覚的アンカーなしで音を定位したりすると、ユーザーの反応が大幅に遅れます。
- **不均一な修正 (Heterogeneous Correction)**: 初回から最終回への角度誤差の統計的に有意な減少は、不一致試行でのみ見られました（中央値 $60.68^\circ$ から $38.17^\circ$ へ低下）。
  * **要点:** 繰り返しの試行を通じて、ユーザーは誤りを部分的に修正し、空間判断を再調整することができます。
- **聴覚ベースラインの安定性 (Auditory Baseline Stability)**: 前後混乱率 (Front-back confusion rate) は全条件で $< 0.3\%$ でした。
  * **要点:** 3次アンビソニックスは、前後があいまいにならない堅牢な聴覚ベースラインを提供し、エラーが音質の悪さではなく視覚バイアスによるものであることを証明しています。

![条件別の初回試行における角度定位誤差](images/1_angular_error_by_condition.png)

![条件別の初回試行における反応時間](images/3_response_time_by_condition.png)

![条件別の初回と最終試行における角度誤差の比較](images/5_first_vs_final_angular_error.png)

---

## 4. 結論と再現 (Conclusion & Reproduction)

**VR/AR UX デザインへの影響:** 高精度な 3D オーディオ単体では、VR 内での視覚的な散漫からユーザーを守ることはできません。没入感のあるユーザー体験には、クロスモーダルな一貫性（視覚要素と 3D オーディオゾーンの同期）が不可欠です。競合または不一致な視覚要素は、ユーザーの注意を乗っ取り、深刻なインタラクション遅延を引き起こします。

**分析の再現手順:**
Python を使用して統計解析と可視化プロットを生成します:

```bash
python data_analysis_pipeline/analyze_data.py
```
