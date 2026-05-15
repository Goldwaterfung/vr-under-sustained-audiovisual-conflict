# Measuring Visual Capture in Virtual Reality Under Sustained Audiovisual Conflict With Third-Order Ambisonics

Creating perceptually congruent virtual environments requires precise spatial audio, yet visual dominance often undermines auditory localization accuracy in VR. While high-order Ambisonics systems offer enhanced spatial resolution, it remains unclear whether they can overcome the ventriloquism effect when visual and auditory information conflict—a critical limitation for VR applications where misleading visual cues are unavoidable. This study addresses this gap by investigating the impact of cross-modal spatial conflict on auditory localization within a high-resolution third-order Ambisonics sound field.

We employ a decoupled tracking paradigm within a third-order Ambisonics VR environment (16-channel loudspeaker array) to investigate whether high-fidelity spatial audio can counteract visual capture. Twenty participants localize sounds under three conditions: (1) a Congruent Condition with co-located visual and auditory stimuli, (2) an Incongruent Condition with a salient visual decoy positioned at minimum 60° angular displacement from the target sound, and (3) an Audio-only Condition with no visual input. Unlike traditional head-turning responses that interrupt visual attention, our paradigm maintains sustained cross-modal conflict by separately tracking head orientation (indexing visual attention toward the decoy) and hand controller pointing (the primary auditory localization response), enabling participants to maintain visual fixation on the decoy while indicating the perceived sound location.

Primary outcome measures include angular error (great-circle distance between response and target), response time, front-back confusion (FBC) rate, and a normalized Visual Bias Index (VBI) quantifying systematic deviation toward the visual decoy. Raw trial data are captured at the session level and processed into analysis-ready datasets through the post-processing pipeline. Statistical analysis uses trial-level linear mixed-effects models with planned pairwise comparisons and effect size quantification. We hypothesize that cross-modal conflict will increase localization error and response time in the Incongruent Condition relative to the Congruent Condition, while complete visual deprivation will yield superior localization compared to misleading visual input. Additionally, we predict that the Audio-only Condition will demonstrate lower FBC rates, providing evidence for the spectral cue fidelity of the third-order Ambisonics system.

Demonstrating that third-order Ambisonics can mitigate visual dominance carries significant implications for VR and AR system design, with direct relevance to gaming interfaces, safety-critical alarm systems, and assistive technologies for visually impaired users. Furthermore, the experimental paradigm establishes a replicable framework for studying multisensory integration in immersive audio-visual environments, contributing to both theoretical models of cross-modal perception and practical guidelines for spatial audio system design in emerging virtual technologies where auditory cues must remain effective despite potentially misleading visual information.

Keywords: Virtual Reality, Spatial Audio, Ambisonics, Multisensory Integration, Auditory Localization, Cross-Modal Conflict, Ventriloquism Effect

## I. INTRODUCTION

Human perception in virtual environments depends on multisensory integration, yet spatial judgments are not determined equally by all modalities. In the presence of audiovisual conflict, vision often dominates because visual cues are typically more salient and behaviorally compelling, producing the ventriloquism effect and related forms of visual capture (Yantis & Egeth, 1999). This issue is particularly important in Virtual Reality (VR), where users must interpret competing sensory information while maintaining accurate spatial awareness. Prior work has shown that visual perspective can strongly influence spatial behavior in VR (Chung & Rajapakse, 2025), but it remains unclear how strongly visual capture persists when the auditory scene is rendered with sufficiently high spatial fidelity to support stable localization judgments (Pietrzak et al., 2023).

Existing audiovisual localization paradigms in VR face two methodological constraints. First, low-resolution or acoustically ambiguous rendering can inflate localization error, making it difficult to determine whether degraded performance reflects genuine cross-modal capture or merely weak auditory evidence. Second, conventional response methods often allow participants to orient the head toward the perceived sound source, which naturally reduces the conflict state before localization is recorded. As a result, many paradigms underestimate the behavioral persistence of visual capture. In the present study, third-order Ambisonics is therefore treated as a controlled spatial-audio foundation rather than as the independent variable. Its role is to provide a high-quality and technically feasible auditory baseline so that the primary research question can focus on how visual interference alters localization behavior when auditory rendering is held constant.

Accordingly, this study is framed as an investigation of visual capture under sustained audiovisual conflict in VR using third-order Ambisonics. We introduce a decoupled response paradigm that separates visual fixation from auditory spatial pointing, allowing participants to continue looking toward a salient visual decoy while indicating perceived sound direction with the hand. This design makes it possible to quantify the behavioral cost of conflict through angular error, visual bias, response time, and head-hand dissociation across congruent, incongruent, and audio-only conditions. The contribution of the study is thus twofold: it provides a controlled method for measuring visual capture without prematurely dissolving the conflict state, and it characterizes how strongly that capture persists when auditory localization is supported by a 16-channel third-order Ambisonics system in an immersive VR environment.

## II. RELATED WORK

### 2.1 Ambisonics Technology and Spatial Resolution
The efficacy of Higher-Order Ambisonics (HOA) in immersive environments is closely tied to the relationship between spherical harmonic order and perceptual localization accuracy. Compared with first-order systems, higher orders encode directional structure more precisely and generally reduce angular error and front-back confusions (Gerzon, 1973; Zotter & Frank, 2019). Empirical studies indicate that localization performance improves substantially when reproduction moves from first- to third-order Ambisonics, while gains beyond that point often diminish under typical laboratory conditions (Huisman et al., 2021; Pietrzak et al., 2023). For experimental VR research, third-order Ambisonics therefore represents a practical compromise between perceptual fidelity and system complexity (Sochaczewska et al., 2025).

This distinction is important for the present study because Ambisonics is not treated as the manipulated independent variable. Instead, third-order Ambisonics is used as a controlled auditory baseline that reduces avoidable acoustic ambiguity during localization judgments. Localization performance is still shaped by decoder choice, loudspeaker configuration, microphone design, and binauralization method, while individualized head-related transfer functions (HRTFs) further improve elevation and front-back accuracy relative to nonindividualized renderings (Wenzel et al., 1993). In interactive environments, however, native support for HOA within standard middleware remains limited, and real-time hybrid frameworks introduce synchronization and latency constraints that are not always considered in perceptual experiments (Aguilar et al., 2024; Shivappa et al., 2016). Taken together, this literature justifies the use of third-order Ambisonics as a sufficiently stable auditory foundation for studying cross-modal behavior in VR rather than as a direct explanatory factor on its own.

### 2.2 Multisensory Integration and Visual Bias
Auditory localization is rarely determined by audition alone; it is strongly shaped by cross-modal interactions, especially when visual information is spatially salient or behaviorally dominant (Colavita, 1974). Contemporary models of multisensory integration, particularly Maximum Likelihood Estimation (MLE), propose that the nervous system weights converging signals according to their relative reliability (Ernst & Banks, 2002). Within this framework, the ventriloquism effect can be understood as a reliability-weighted spatial percept in which auditory judgments are displaced toward vision when visual information is treated as more certain (Alais & Burr, 2004). For the present study, this theoretical background motivates the expectation that visual capture should remain observable even when the auditory scene is rendered at high quality.

These interactions are further described by Bayesian causal inference models, in which observers estimate whether visual and auditory signals originate from a common source (Körding et al., 2007). Integration is promoted by spatiotemporal congruence, often discussed as the unity assumption, whereas larger disparities can weaken binding or promote segregation (Chen & Spence, 2017; Rohe & Noppeney, 2015). At the behavioral level, suppressing a salient visual decoy also requires attentional control and inhibitory processing (Spence & Driver, 1997; Tay et al., 2022). This effort is often reflected in slower responses and other conflict-related costs, suggesting that audiovisual competition can alter both localization accuracy and decision dynamics even when the auditory rendering itself is stable (Sinnett et al., 2007; Talsma et al., 2010).

### 2.3 Methodological Challenges in Measuring Conflict
A central challenge in quantifying these processes lies in the response mechanisms used by conventional audiovisual localization paradigms. Participants often orient the head toward the perceived sound source, which naturally reduces the conflict state as the visual decoy leaves central view or becomes less behaviorally dominant (Gulli et al., 2022). Under those conditions, measured responses may underestimate the persistence of visual capture because the act of responding also changes the sensory situation being measured.

The present study addresses this limitation with a decoupled response paradigm that separates visual fixation from auditory spatial pointing. Rather than treating Ambisonics decoding as the primary causal variable, the study uses a real-time third-order Ambisonics pipeline as the auditory context within which sustained audiovisual conflict can be measured. This allows the experiment to evaluate visual bias, response time cost, and head-hand dissociation while preserving the conflict state during the localization judgment itself. In this way, the methodological contribution of the study is a more controlled framework for measuring visual capture in immersive VR.

## III. Research Questions and Hypotheses

### 3.1 Research Questions

**Research Question 1 (RQ1)** asks how strongly incongruent visual information biases auditory localization under sustained audiovisual conflict in VR when auditory rendering is held constant with third-order Ambisonics. The principal outcomes for RQ1 are trial-level angular error ($\Delta\sigma$) and the Visual Bias Index (VBI).

**Research Question 2 (RQ2)** asks whether the decoupled response paradigm can reveal the behavioral cost of resisting visual capture during sustained conflict. The principal outcomes for RQ2 are Head-Hand Dissociation and response time (RT).

**Research Question 3 (RQ3)** asks how auditory localization performance in the Audio-only Condition compares with Congruent and Incongruent conditions, thereby characterizing baseline performance when misleading visual information is absent. The principal outcomes for RQ3 are mean angular error and the front-back confusion (FBC) rate.

### 3.2 Hypotheses

**H1 (Visual Capture and Systematic Bias).** In the Incongruent Condition, mean angular error ($\Delta\sigma$) will be significantly higher than in the Congruent Condition, and mean VBI will be significantly greater than zero. This would indicate that auditory localization responses are systematically shifted toward the visual decoy under sustained conflict.

**H2 (Conflict Cost and Response Dissociation).** Mean response time will be significantly longer in the Incongruent Condition than in the Congruent Condition, and mean Head-Hand Dissociation will be significantly larger in the Incongruent Condition than in the Congruent Condition. Together, these results would indicate that resisting visual capture requires additional processing time and stronger separation between visual attention and manual localization response.

**H3 (Audio-Only Baseline Advantage Over Conflict).** Mean angular error in the Audio-only Condition will be lower than in the Incongruent Condition. This would indicate that localization improves when misleading visual competition is removed, even though the auditory rendering remains the same.

**H4 (Condition Differences in Front-Back Confusion).** FBC rate will differ across conditions, with the Incongruent Condition expected to show the highest confusion rate and the Congruent and Audio-only conditions expected to show lower rates. This would indicate that sustained visual conflict disrupts stable directional judgments more than conditions without misleading visual information.

**H5 (Limited Added Benefit of Congruent Visual Information).** No statistically significant difference in mean angular error ($\Delta\sigma$) is predicted between the Congruent Condition and the Audio-only Condition. This would suggest that, once misleading conflict is removed, high-fidelity auditory rendering is sufficient to support localization performance comparable to that observed with matching audiovisual cues.

## IV. Research Methodology

### 4.1 Experimental Design

This study used a within-subjects design to examine visual capture under sustained audiovisual conflict in VR. Each participant completed all three conditions so that individual differences in auditory acuity, motor precision, and response strategy were controlled within participant rather than across groups (Ahrens et al., 2019; Huisman et al., 2021). Condition order was randomized and counterbalanced to reduce order, learning, and fatigue effects. Participants were screened for normal hearing (pure tone audiometry < 25 dB HL), normal or corrected-to-normal vision, and no history of VR motion sickness; handedness and prior familiarity with the hypothesis should be reported if they were collected.

The experiment was implemented in the Unity 3D engine, which managed trial presentation, timing, real-time stimulus control, and the three experimental conditions. The main experiment comprised 60 trials, with 20 trials per condition, preceded by 5 practice trials in the Congruent condition. Practice lasted approximately 3 minutes, the main block approximately 20 to 25 minutes, and the post-experiment questionnaire approximately 5 minutes. Participants were instructed to indicate the perceived position of the target sound source. In the Congruent condition, a visible target and its sound were presented from the same direction, providing the audiovisual baseline. In the Incongruent condition, a highly salient visual decoy was presented while the target sound was rendered from a different direction, with the actual offset constrained to the 60°-65° range and randomized to the left or right. In the Audio-only condition, no spatial visual cue was presented; participants localized the target sound in a visually uniform environment. Together, these conditions isolated matched audiovisual localization, visually induced interference, and auditory baseline performance in the absence of misleading visual information.

To preserve the conflict state during response, the study adopted a decoupled tracking paradigm (Gulli et al., 2022). Three angular streams were recorded per trial: the target angle $\left(\theta_{Target}, \phi_{Target}\right)$, defined as the egocentric direction from head position to the ground-truth sound source at the response snapshot; the head angle $\left(\theta_{Head}, \phi_{Head}\right)$, sampled continuously from the HMD forward vector; and the hand angle $\left(\theta_{Hand}, \phi_{Hand}\right)$, defined by the active controller's pointing direction at the first confirm input. The confirm press was the response event used for analysis, while continuous head sampling was retained for trial-level head statistics. This separation allowed participants to keep visual attention on the decoy while indicating perceived sound direction with the hand.

The primary dependent variable was angular error, computed as the great-circle distance between the hand direction and the target direction:

$\Delta\sigma = \arccos\!\left(\sin\phi_{Target}\sin\phi_{Hand} + \cos\phi_{Target}\cos\phi_{Hand}\cos(\theta_{Target}-\theta_{Hand})\right)$

The input to $\arccos$ was clamped to $[-1,1]$ before evaluation to avoid numerical instability. Reaction time (RT) was measured from sound onset to the participant's confirmation response. Front-back confusion (FBC) was coded when the response fell in the hemisphere opposite the target and within $30^\circ$ of the target's interaural mirror position, following prior work on horizontal localization ambiguity (Fischer et al., 2020; Wightman & Kistler, 1999).

Two auxiliary measures were used to characterize visual capture and response decoupling. The Visual Bias Index (VBI) is defined as
$VBI = \frac{\Delta\sigma_{Target}-\Delta\sigma_{Decoy}}{\Delta\sigma_{Target}+\Delta\sigma_{Decoy}}$,
where positive values indicate responses closer to the decoy than to the true sound source. Head-Hand Dissociation is the great-circle distance between head orientation and hand pointing at the response snapshot:
$Dissociation = \arccos\!\left(\sin\phi_{Head}\sin\phi_{Hand} + \cos\phi_{Head}\cos\phi_{Hand}\cos(\theta_{Head}-\theta_{Hand})\right)$.
This metric captured the degree to which participants could look toward the decoy while pointing elsewhere.

### 4.2 Experimental System Setup

The experimental setup combined VR presentation, loudspeaker-based Ambisonics playback, motion tracking, and structured trial logging. A six-degree-of-freedom VR headset provided head tracking and visual stimulus presentation, and a hand controller supplied the pointing response. Spatial audio was rendered with third-order Ambisonics and decoded to a 16-channel loudspeaker array, consistent with the $(N+1)^2 = 16$ output requirement for third-order reproduction. The decoding stage used a Wwise HOA decoder, and the audio configuration was held constant across conditions so that observed effects could be attributed to visual conflict rather than differences in auditory rendering quality. Source position, playback timing, and visual stimulus state were controlled in real time during the experiment.

Raw trial events were logged at the session level and later processed into analysis-ready datasets. Each trial record captured trial ID, condition, onset and response timestamps, target and decoy angles, head and hand angles at response, angular error, front-back confusion status, Visual Bias Index, and head-hand dissociation. After each session, the raw logs were checked for missing values, inconsistent timestamps, and non-finite measurements before post hoc preprocessing and analysis.

### 4.3 Experimental Procedure

A target sample size of 20 participants was determined via an a priori power analysis (G*Power) for a one-way repeated-measures ANOVA. This sample size is sufficient to detect a medium-to-large effect size (Cohen's $f = 0.295$) with 80% statistical power at an $\alpha$ level of 0.05.

Each session contained three phases. First, participants completed five practice trials in the Congruent condition to learn the interface and task; these data were discarded. Second, participants completed 60 main trials: 20 Congruent, 20 Incongruent, and 20 Audio-only. Trial order was randomized and counterbalanced across participants. Between trials, participants returned to a neutral forward posture aided by a visual orienting cue at $0^\circ$ azimuth. The inter-trial interval was jittered between 1,500 and 2,500 ms to reduce anticipatory responding and to limit carryover from the previous trial, including short-term ventriloquism aftereffects (Honbolygó et al., 2012). Third, participants completed a short post-experiment questionnaire on perceived difficulty, mismatch salience, and strategy use.

### 4.4 Data Processing

Raw session logs were converted into trial-level records, and only the first response attempt per trial was used for analysis. Raw Unity coordinates were converted from Cartesian to spherical form. Azimuth was defined with Unity forward ($+Z$) as $0^\circ$ and right ($+X$) as positive, using $\mathrm{atan2}(x,z)$. Elevation was computed from the vertical component relative to vector magnitude. All angles were wrapped to a consistent $[-180^\circ, 180^\circ]$ convention before error metrics were derived. Trial-level error metrics were then aggregated by participant and condition for inferential testing, while retaining the underlying trial-level records for mixed-effects modeling.

Trials were excluded if RT fell below 150 ms, representing a physiological floor for intentional auditory-motor responses (Ratcliff, 1993). Slow outliers were identified dynamically using Median Absolute Deviation (MAD) (Leys et al., 2013): trials with an RT exceeding $3 \times MAD$ from the participant's condition-level median were excluded as non-task behavior.

For the primary Incongruent Condition analysis, trials were excluded when the head-decoy angular distance exceeded $30^\circ$ at the response snapshot. Because the hardware does not include an integrated eye-tracker, head orientation was used as a proxy for visual gaze. Based on eye-head coordination literature indicating that the eye-only gaze range typically falls within approximately $30^\circ$ to $55^\circ$ (Guitton & Volle, 1987; Stahl, 1999), this conservative threshold ensured that the primary analysis focused on trials in which the decoy remained within the participant's functional field of view.

When angular error exceeded 90°, the trial was compared against the mirrored target direction. If the response satisfied the FBC criterion it was coded as a front-back confusion; otherwise the trial was retained and handled through the Linear Mixed-Effects Models (LMMs), which naturally down-weight large spatial deviations without hard deletion (Wilcox, 2012).

No participants were excluded from the mixed-effects analyses. Accordingly, the main analyses quantified localization performance specifically during sustained visual capture, while preserving all alignment-unfiltered but RT-clean trials for a supplementary analysis to capture the generalized behavioral reality of the condition.

### 4.5 Statistical Analysis

Descriptive statistics included condition-level medians and error distributions computed from the processed trial-level dataset. The preprocessing pipeline first converted raw session logs into analysis-ready CSV files, then separated the data into a main analysis set and a supplementary unfiltered set. The main analysis retained non-practice trials that passed the RT and alignment rules, while the supplementary set retained RT-clean trials regardless of head-decoy alignment.

The primary inferential approach used linear mixed-effects models (LMMs) to preserve trial-level variance and accommodate the right-skewed nature of response-time data (Baayen et al., 2008; Lo & Andrews, 2015). For angular error and response time, LMMs were fitted with Condition (Congruent, Incongruent, Audio-only) as a fixed effect, random intercepts for Participant, and random slopes for Trial Order. Planned pairwise contrasts compared Incongruent vs. Congruent, Incongruent vs. Audio-only, and Audio-only vs. Congruent, with Bonferroni correction setting the adjusted threshold to $\alpha = 0.0167$. Effect sizes for paired contrasts were reported as Cohen's $d_z$ (Bakeman, 2005; Lakens, 2013).

FBC rate was analyzed separately as a categorical outcome. For each participant and condition, FBC rate was the proportion of valid trials classified as front-back confusions. An omnibus Cochran's $Q$ test assessed whether FBC rates differed across conditions; significant omnibus results were followed up with exact McNemar tests (Agresti, 2013).

VBI and Head-Hand Dissociation tested the two central process claims. Participant-level median VBI in the Incongruent condition was compared against zero with a one-sample Wilcoxon signed-rank test; a value significantly greater than zero indicated systematic bias toward the decoy. Participant-level medians of Head-Hand Dissociation in the Congruent and Incongruent conditions were compared with a Wilcoxon signed-rank test. An exploratory mixed-effects model additionally tested whether trial-level RT predicted trial-level VBI, retaining within-participant dependency to assess whether longer processing times reflected resistance to capture or unresolved conflict.

## References

Agresti, A. (2013). Categorical data analysis (3rd ed.). John Wiley & Sons.

Ahrens, A., Lund, K. D., Marschall, M., & Dau, T. (2019). Sound source localization with varying amount of visual information in virtual reality. PLoS ONE, 14(3), e0214603. https://doi.org/10.1371/journal.pone.0214603

Baayen, R. H., Davidson, D. J., & Bates, D. M. (2008). Mixed-effects modeling with crossed random effects for subjects and items. Journal of Memory and Language, 59(4), 390–412. https://doi.org/10.1016/j.jml.2007.12.005

Bakeman, R. (2005). Recommended effect size statistics for repeated measures designs. Behavior Research Methods, 37(3), 379–384. https://doi.org/10.3758/BF03195707

Bates, D., Mächler, M., Bolker, B., & Walker, S. (2015). Fitting linear mixed-effects models using lme4. Journal of Statistical Software, 67(1), 1–48. https://doi.org/10.18637/jss.v067.i01

Brysbaert, M., & Stevens, M. (2018). Power analysis and effect size in mixed effects models: A tutorial. Journal of Cognition, 1(1), Article 9. https://doi.org/10.5334/joc.10

Faul, F., Erdfelder, E., Lang, A.-G., & Buchner, A. (2007). G*Power 3: A flexible statistical power analysis program for the social, behavioral, and biomedical sciences. Behavior Research Methods, 39(2), 175–191. https://doi.org/10.3758/bf03193146

Fischer, T., Caversaccio, M., & Wimmer, W. (2020). A front-back confusion metric in horizontal sound localization. Proceedings of the 2020 ACM International Symposium on Wearable Computers, 14–18. https://doi.org/10.1145/3385955.3407928

Guitton, D., & Volle, M. (1987). Gaze control in humans: eye and head coordination during orienting movements to targets within and beyond the oculomotor range. Journal of Neurophysiology, 58(3), 427-459. https://doi.org/10.1152/jn.1987.58.3.427

Gulli, A., Fontana, F., Orzan, E., Aruffo, A., & Muzzi, E. (2022). Spontaneous head movements support accurate horizontal auditory localization in a virtual visual environment. PLoS ONE, 17(12), e0278705. https://doi.org/10.1371/journal.pone.0278705

Honbolygó, F., Veller, L., & Csépe, V. (2012). Ventriloquism aftereffect in a virtual audio-visual environment. https://doi.org/10.1109/CogInfoCom.2012.6422028

Huisman, T., Ahrens, A., & MacDonald, E. N. (2021). Ambisonics sound source localization with varying amount of visual information in virtual reality. Frontiers in Virtual Reality, 2, 722321. https://doi.org/10.3389/frvir.2021.722321

Kang, H. (2015). Sample size determination for repeated measures design using G*Power software. Anesthesia and Pain Medicine, 10(1), 6–15. https://doi.org/10.17085/APM.10.1.6

Lakens, D. (2013). Calculating and reporting effect sizes to facilitate cumulative science: A practical primer for t-tests and ANOVAs. Frontiers in Psychology, 4, 863. https://doi.org/10.3389/fpsyg.2013.00863

Leys, C., Ley, C., Klein, O., Bernard, P., & Licata, L. (2013). Detecting outliers: Do not use standard deviation around the mean, use absolute deviation around the median. Journal of Experimental Social Psychology, 49(4), 764–766. https://doi.org/10.1016/j.jesp.2013.03.013

Lo, S., & Andrews, S. (2015). To transform or not to transform: Using generalized linear mixed models to analyse reaction time data. Frontiers in Psychology, 6, 1171. https://doi.org/10.3389/fpsyg.2015.01171

Ratcliff, R. (1993). Methods for dealing with reaction time outliers. Psychological Bulletin, 114(3), 510–532. https://doi.org/10.1037/0033-2909.114.3.510

Stahl, J. S. (1999). Amplitude of human head movements associated with horizontal saccades. Experimental Brain Research, 126(1), 41-54. https://doi.org/10.1007/s002210050715

Whelan, R. (2008). Effective analysis of reaction time data. The Psychological Record, 58(3), 475–482. https://doi.org/10.1007/BF03395630

Wightman, F. L., & Kistler, D. J. (1999). Resolution of front-back ambiguity in spatial hearing by listener and source movement. The Journal of the Acoustical Society of America, 105(5), 2841–2853. https://doi.org/10.1121/1.426899

Wilcox, R. R. (2012). Introduction to robust estimation and hypothesis testing (3rd ed.). Academic Press.


## References

Aguilar, E. M., et al. (2024). Assessing Ambisonics Sound Source Localization by Means of Virtual Reality and Gamification Tools. *Applied Sciences, 14*(17), 7986. https://doi.org/10.3390/app14177986

Alais, D., & Burr, D. (2004). The ventriloquist effect results from near-optimal bimodal integration. *Current Biology, 14*(3), 257–262. https://doi.org/10.1016/j.cub.2004.01.029

Chen, Y.-C., & Spence, C. (2017). Assessing the role of the ‘unity assumption’ on multisensory integration: A review. *Frontiers in Psychology, 8*, Article 445. https://doi.org/10.3389/fpsyg.2017.00445

Colavita, F. B. (1974). Human sensory dominance. *Perception & Psychophysics, 16*(2), 409–412. https://doi.org/10.3758/BF03203962

Ernst, M. O., & Banks, M. S. (2002). Humans integrate visual and haptic information in a statistically optimal fashion. *Nature, 415*(6870), 429–433. https://doi.org/10.1038/415429a

Gerzon, M. A. (1973). Periphony: With-height sound reproduction. J. Audio Eng. Soc., vol. 21, pp. 2-10

Gulli, A., Fontana, F., Orzan, E., Aruffo, A., & Muzzi, E. (2022). Spontaneous head movements support accurate horizontal auditory localization in a virtual visual environment. *PLoS ONE, 17*(12), e0278705. https://doi.org/10.1371/journal.pone.0278705

Huisman, T., Ahrens, A., & MacDonald, E. N. (2021). Ambisonics sound source localization with varying amount of visual information in virtual reality. *Frontiers in Virtual Reality, 2*, Article 722321. https://doi.org/10.3389/frvir.2021.722321

Körding, K. P., et al. (2007). Causal inference in multisensory perception. *PLoS ONE, 2*(9), Article e943. https://doi.org/10.1371/journal.pone.0000943

Pietrzak, A. P., Sagasti, A., San Martín, R., & Eguinoa, R. (2023). Localization errors in binaural reproduction of first and third order ambisonic recordings. *Proceedings of Forum Acusticum*. https://doi.org/10.61782/fa.2023.1103

Rohe, T., & Noppeney, U. (2015). Cortical hierarchies perform Bayesian causal inference in multisensory perception. *PLOS Biology, 13*(2), Article e1002073. https://doi.org/10.1371/journal.pbio.1002073

Shivappa, S., Morrell, M., Sen, D., et al. (2016). Efficient, compelling, and immersive VR audio experience using scene-based audio/higher order Ambisonics.

Sinnett, S., Spence, C., & Soto-Faraco, S. (2007). Visual dominance and attention: The Colavita effect revisited. *Perception & Psychophysics, 69*(5), 673–686. https://doi.org/10.3758/BF03193770

Sochaczewska, K., et al. (2025). Minimum audible angle in 3rd-order ambisonics in horizontal plane for different ambisonic decoders. *Applied Sciences, 15*(12), 6815. https://doi.org/10.3390/app15126815

Spence, C., & Driver, J. (1997). Audiovisual links in exogenous covert spatial orienting. *Perception & Psychophysics, 59*(1), 1–22. https://doi.org/10.3758/BF03206843

Talsma, D., Senkowski, D., Soto-Faraco, S., & Woldorff, M. G. (2010). The multifaceted interplay between attention and multisensory integration. *Trends in Cognitive Sciences, 14*(9), 400–410. https://doi.org/10.1016/j.tics.2010.06.008

Tay, D., Jannati, A., Green, J. J., & McDonald, J. J. (2022). Dynamic inhibitory control prevents salience-driven capture of visual attention. *Journal of Experimental Psychology: Human Perception and Performance, 48*(8), 844–858. https://doi.org/10.1037/xhp0000972

Wenzel, E. M., Arruda, M., Kistler, D. J., & Wightman, F. L. (1993). Localization using nonindividualized head-related transfer functions. *The Journal of the Acoustical Society of America, 94*(1), 111–123. https://doi.org/10.1121/1.407089

Zotter, F., & Frank, M. (2019). XY, MS, and first-order Ambisonics. In *Springer topics in signal processing*. https://doi.org/10.1007/978-3-030-17207-7_1

Honbolygó, F., Veller, L., & Csépe, V. (2012). Ventriloquism aftereffect in a virtual audio-visual environment. https://doi.org/10.1109/CogInfoCom.2012.6422028


## References

Pietrzak, A. P., Sagasti, A., San Martín, R., & Eguinoa, R. (2023). Localization errors in binaural reproduction of first and third order ambisonic recordings. *Proceedings of Forum Acusticum*. https://doi.org/10.61782/fa.2023.1103

Chung, Chien-Lin & Rajapakse, Janaka. (2025). Exploring Spatial Proximity and Relationships in a Multi-Perspective VR Game Design. 10.1109/ICAC69156.2025.11361516. 

Yantis, S., & Egeth, H. E. (1999). On the distinction between visual salience and stimulus-driven attentional capture. *Journal of Experimental Psychology: Human Perception and Performance, 25*(3), 661–676. https://doi.org/10.1037/0096-1523.25.3.661
