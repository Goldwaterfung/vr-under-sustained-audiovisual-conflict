<div align="center">

# 3차 앰비소닉스 기반의 지속적인 시청각 충돌 환경에서 가상현실 내 시각적 포획(Visual Capture) 측정

**VR 연구 프로젝트: 공간 음향 및 행동 분석**  
*IEEE International Conference on Virtual Reality 2026 게재*  
[IEEE Xplore](https://ieeexplore.ieee.org/document/11672319) | DOI: [10.1109/ICVR70658.2026.11672319](https://doi.org/10.1109/ICVR70658.2026.11672319)

![Unity](https://img.shields.io/badge/Unity-2022.3+-black?logo=unity)
![C#](https://img.shields.io/badge/C%23-DotNet-blue?logo=csharp)
![Wwise](https://img.shields.io/badge/Wwise-Spatial%20Audio-red)
![Python](https://img.shields.io/badge/Python-3.10+-green?logo=python)

[English](README.md) | [简体中文](README.zh-CN.md) | [繁體中文](README.zh-TW.md) | [日本語](README.ja.md) | [한국어](README.ko.md)

본 저장소에는 연구 논문의 Unity VR 실험 구현체, 원본 연구 데이터셋 및 데이터 분석 스크립트가 포함되어 있습니다. *(참고: Ambisonics 오디오 디코더는 본 공개 저장소에 포함되어 있지 않습니다. 공간 음향 디코딩 파이프라인에 관심이 있으신 경우 직접 문의해 주시기 바랍니다.)*

</div>

---

가상현실 세계에 발을 들여놓았다고 상상해 보세요. 왼쪽에서는 명확한 발소리가 들려오지만, 오른쪽에서는 흥미로운 시각적 반짝임이 눈길을 사로잡습니다. 그 찰나의 감각적 충돌 순간, **당신의 뇌는 과연 어느 감각을 신뢰할까요—귀로 들은 것인가요, 아니면 눈으로 본 것인가요?**

공간 연산(Spatial Computing)과 혼합 현실(MR)이 디지털 그래픽과 물리적 공간을 융합함에 따라, 인간이 감각적 충돌을 어떻게 처리하는지 이해하는 것은 매우 중요해졌습니다. 본 프로젝트는 가상 세계가 의도적으로 시각과 청각을 분리할 때 인간 지각의 경계를 탐구합니다.

---

## 1. 핵심 요약 (Executive Summary)

* **연구를 이끄는 질문:** VR 환경에서 시각과 청각 신호가 서로 충돌할 때, 고해상도 3D 공간 음향이 인간의 주의를 효과적으로 유도할 수 있을까요, 아니면 시각이 청각을 압도할까요?
* **실험 시스템 구축:** 16채널 고해상도 3D 공간 음향(3차 앰비소닉스)과 사용자의 시선 방향 및 손 지시 방향을 정밀 측정하는 분리형(Decoupled) 운동 트래킹 시스템을 갖춘 VR 실험 플랫폼을 설계했습니다.
* **주요 발견 (*시각적 포획 / Visual Capture*):** 시각이 압도적으로 우위를 점합니다. 실제 음원으로부터 60°~65° 떨어진 위치에 시각적 디코이가 배치되면, 아무리 선명한 3D 오디오가 재생되더라도 사용자의 초기 공간 판단은 거의 완전히 시각 객체 쪽으로 끌려갑니다.
* **인지적 비용:** 시각적 방해 요소를 이겨내는 것은 정신적으로 큰 피로를 유발합니다. 이러한 감각 충돌을 해소하는 과정에서 사용자 반응 시간이 **1.6초 이상** 현저히 지연되었습니다.
* **핵심 시사점:** 고음질 오디오 단독으로는 시각적으로 혼란스럽거나 불일치하는 VR 경험을 구원할 수 없습니다. 시각과 청각이 충돌할 때, 인간의 뇌는 반응 속도, 인지적 부하, 몰입감을 희생하면서 기본적으로 시각을 선택합니다.

---

## 2. 실험 장치 및 데이터 파이프라인 (Experimental Apparatus & Data Pipeline)

### 연구 환경
* **VR 실험 플랫폼 (Unity 3D):** 조건 무작위화, 트라이얼 진행 및 6DoF 분리형 트래킹 오케스트레이션.
* **공간 음향 렌더링 (Wwise):** 16채널 3차 앰비소닉스 (Third-Order Ambisonics) 청각 베이스라인 생성.
* **데이터 수집 시스템:** 마이크로 시도 트래킹 및 마크로 트라이얼 요약을 동기화하는 맞춤형 텔레메트리.
* **통계 분석 (Python):** 유의성 검정 및 데이터 시각화를 위한 자동화 파이프라인.

<table>
  <thead>
    <tr>
      <th width="50%">공간 음향 연구실(구형 스피커 돔)</th>
      <th width="50%">VR 실험 환경</th>
    </tr>
  </thead>
  <tbody>
    <tr>
      <td align="center" width="50%"><img src="images/sound-lab.jpg" alt="공간 음향 연구실" width="450"></td>
      <td align="center" width="50%"><img src="images/experiment.jpg" alt="VR 실험 환경" width="450"></td>
    </tr>
  </tbody>
</table>

### 저장소 구조

```text
vr-under-sustained-audiovisual-conflict/
├── Assets/
│   ├── ResearchData/                   # 원본 참가자 세션 로그 (P000/Session_*)
│   │   └── Participant_P000/
│   │       └── Session_YYYYMMDD_HHMMSS/
│   │           ├── trials.csv          # 마크로 트라이얼 수준 요약 기록
│   │           └── trials.jsonl        # 마이크로 시도별 궤적 기록
│   └── Scripts/
│       ├── Experiment/                 # 실험 트래킹 및 로깅 메트릭
│       │   ├── ExperimentTrackingManager.cs  # 메인 데이터 오케스트레이션 허브
│       │   ├── Logging/                # CsvTrialWriter, JsonlTrialWriter, ExperimentLogger
│       │   ├── Math/                   # SphericalAngles, SphericalUtil, GreatCircle
│       │   ├── Metrics/                # MetricsCalculator (AngularError, VBI, FBC)
│       │   └── Tracking/               # HeadTracker, HandPointer
│       ├── Game/                       # 트라이얼 진행 및 VR 상호작용
│       │   ├── Managers/               # LevelManager (트라이얼 일정, 조명)
│       │   ├── Player/                 # VRPlayerController (SphereCast 레이 빔, 트리거 입력)
│       │   └── Target/                 # TargetManager (3가지 조건의 생성 규칙)
│       ├── Nav/                        # 이동 및 동적 사운드 오프셋 계산
│       │   ├── Nav Loop.cs             # 불일치 60°-65° 동적 음원 회전
│       │   └── GoalMovement.cs         # 스플라인 이동
│       └── Sound/                      # 공간 음향 미들웨어 (Wwise) 트리거
│           ├── DirectTrigger.cs        # Wwise 동물 오디오 이벤트 게시
│           └── EnableDecode.cs         # 공간 Ambisonics 디코딩 토글
├── data_analysis_pipeline/
│   └── analyze_data.py                 # 데이터 집계 및 통계 플롯 파이프라인
```

### 데이터 수집 형식

세션은 `Assets/ResearchData/Participant_P000/Session_<Timestamp>/`에 자동으로 기록됩니다:

#### `trials.csv`
집계된 단일 트라이얼 지표를 포함합니다:
- `TrialID`, `Condition` (`Congruent` 일치, `Incongruent` 불일치, `AudioOnly` 오디오 전용)
- `Response_Time_ms`, `Trial_Success`
- `Target_Azimuth_deg`, `Target_Elevation_deg`, `Decoy_Azimuth_deg`, `Decoy_Elevation_deg`
- `Head_Azimuth_AtClick_deg`, `Hand_Azimuth_deg`, `Hand_Elevation_deg`
- `Angular_Error_deg`, `Visual_Bias_Index`, `Front_Back_Confusion`, `Head_Hand_Dissociation_deg`

#### `trials.jsonl`
각 트라이얼에 대한 상세 시도 기록을 포함하며, 트라이얼 내 공간 수정 궤적을 캡처하기 위해 모든 개별 지시 시도(`AttemptsAllowed = 3`)를 기록합니다.

---

## 3. 과학적 엄밀성 및 실험 패러다임 (Scientific Rigor & Paradigm)

가상현실(VR)에서 시각적 단서는 정교한 청각 정위(복화술 효과 / Ventriloquism Effect)를 자주 지배합니다. 본 프로젝트는 고해상도 **3차 앰비소닉스 (Third-Order Ambisonics)**(16채널)로 청각 장면을 렌더링할 때 시각적 포획 현상이 지속되는지 검증하고, 참가자가 반복적인 응답 시도를 통해 공간 판단을 어떻게 수정하는지 측정합니다.

충돌 상태를 사전에 손상시키지 않고 시각적 포획을 측정하기 위해, 본 프로젝트는 **분리형 트래킹 패러다임 (Decoupled Tracking Paradigm)**을 구현했습니다. 참가자는 시각적 디코이를 향해 머리 방향을 유지하는 동시에 손에 든 VR 컨트롤러 포인터로 인지된 소리 방향을 독립적으로 보고합니다.

### 실험 조건

실험은 **5회의 연습 트라이얼**(일치)에 이어 **60회의 본 트라이얼**(조건당 20회 트라이얼, Fisher–Yates 셔플로 무작위화)로 구성됩니다.

| 조건 (Condition) | 시각적 단서 (Visual Cue) | 청각적 단서 (Auditory Cue) | 공간적 차이 (Spatial Disparity) | 조명 상태 (Lighting State) |
| :--- | :--- | :--- | :--- | :--- |
| **Congruent (일치)** | 가시적 3D 타겟 | 타겟 동물 소리 | $0^\circ$ (동일 위치) | 일반 환경 (1.5 lx) |
| **Incongruent (불일치)** | 가시적 디코이 메시 | 타겟 동물 소리 | $60^\circ \text{ ~ } 65^\circ$ 오프셋 | 일반 환경 (1.5 lx) |
| **Audio-only (오디오 전용)** | 숨김 (렌더러 비활성화) | 타겟 동물 소리 | N/A (순수 오디오) | 암전 환경 ($0$ lx) |

### 분리형 트래킹 메커니즘
- **머리 벡터 ($\theta_{\text{Head}}, \phi_{\text{Head}}$)**: HMD 정면 방향에서 지속적으로 샘플링되며 시각적 타겟/디코이를 향한 시선 방향의 대리 지표로 작동합니다.
- **손 벡터 ($\theta_{\text{Hand}}, \phi_{\text{Hand}}$)**: 트리거 확인 순간에 활성 VR 컨트롤러 포인팅 빔에서 캡처됩니다.
- **충돌 유지**: 불일치(Incongruent) 트라이얼에서는 시스템이 시각적 에이전트를 기준으로 플레이어 카메라 주변에서 Wwise 음원 위치를 무작위 $60^\circ\text{--}65^\circ$ Y축 각도로 동적 회전시킵니다. 이를 통해 타겟이 이동해도 충돌 상태가 유지됩니다.

### 정량적 연구 결과

- **시각적 포획 (Visual Capture)**: 불일치 시각 단서는 첫 번째 시도의 각도 오차를 중앙값 $60.35^\circ$(시각 편향 지수 $\text{VBI} = 0.738$)까지 상승시켰으며, 이는 일치 트라이얼의 $6.90^\circ$와 대비됩니다 ($p < 0.001$).
  * **핵심 시사점:** 시각적 타겟은 첫눈에 소리 정위를 매우 강력하게 압도합니다.
- **인지적 오버헤드 (Cognitive Overhead)**: 반응 시간은 불일치($6235 \text{ ms}$) 및 오디오 전용($6454 \text{ ms}$) 트라이얼에서 일치($4592 \text{ ms}$) 트라이얼보다 유의미하게 길었습니다.
  * **핵심 시사점:** 시각적 방해에 저항하거나 시각적 앵커 없이 소리를 정위하는 것은 사용자의 반응 속도를 크게 지연시킵니다.
- **이질적 수정 (Heterogeneous Correction)**: 오직 불일치 트라이얼에서만 첫 번째 시도에서 최종 시도로의 통계적으로 유의미한 각도 오차 감소가 나타났습니다 (중앙값 $60.68^\circ$에서 $38.17^\circ$로 감소).
  * **핵심 시사점:** 반복적인 시도를 통해 사용자는 오차를 부분적으로 수정하고 공간 판단을 다시 조율할 수 있습니다.
- **청각 베이스라인 안정성 (Auditory Baseline Stability)**: 전후 혼동률 (Front-back confusion rate)은 모든 조건에서 $< 0.3\%$였습니다.
  * **핵심 시사점:** 3차 앰비소닉스는 전후 모호성이 없는 견고한 청각 베이스라인을 제공하며, 오차가 음질 저하가 아닌 시각적 편향 때문임을 증명합니다.

![조건별 첫 번째 시도의 각도 정위 오차](images/1_angular_error_by_condition.png)

![조건별 첫 번째 시도의 반응 시간](images/3_response_time_by_condition.png)

![조건별 첫 번째 시도와 최종 시도의 각도 오차 비교](images/5_first_vs_final_angular_error.png)

---

## 4. 결론 및 재현 (Conclusion & Reproduction)

**VR/AR UX 디자인에 대한 함의:** 고해상도 3D 오디오만으로는 VR 내에서 사용자를 시각적 방해 요소로부터 보호할 수 없습니다. 몰입감 있는 사용자 경험을 위해서는 크로스모달 일치성(시각적 요소와 3D 오디오 영역의 정렬)이 필수적입니다. 충돌하거나 불일치하는 시각적 요소는 사용자의 주의를 빼앗고 심각한 상호작용 지연을 유발합니다.

**분석 재현 방법:**
Python을 사용하여 통계 분석 및 시각화 그래프를 생성합니다:

```bash
python data_analysis_pipeline/analyze_data.py
```
