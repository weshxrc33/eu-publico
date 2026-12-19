// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultInstantSurveyController : UIPopupWindowController // TypeDefIndex: 17877
{

	// Fields
	private const int SCORE_RANGE_MIN = 1;
	private const int SCORE_RANGE_MAX = 5;
	private const int SCORE_OKAY_VALUE = 3;
	private const int ANSWER_VALUE_YES = 1;
	private const int ANSWER_VALUE_NO = 2;
	private UIHudMatchResultInstantSurveyView m_View; // 0xF0
	private UIModelInstantSurvey m_Model; // 0xF8
	private EQuickFeedbackTriggerScene m_Scene; // 0x100
	private uint m_GameMode; // 0x104
	private uint m_MatchMode; // 0x108
	private UIModelInstantSurvey.QuickFeedbackQuestionGroup m_CurrentQuestionGroup; // 0x110
	private QuickFeedbackQuestDesc m_CurrentQuestion; // 0x118
	private readonly List<UIHudMatchResultInstantSurveyScoreItemController> m_ScoreItemCtrls; // 0x120
	private readonly HashSet<uint> m_AskedQuestionIdsThisSession; // 0x128
	private readonly HashSet<uint> m_AnsweredQuestionIdsThisSession; // 0x130
	private readonly List<EventLogger.QuickFeedbackAnswerRecord> m_AnswerRecordsThisSession; // 0x138
	private int m_SelectedScore; // 0x140
	private bool m_Submitting; // 0x144
	private uint m_AutoCloseDelayCall; // 0x148
	private uint m_AnswerVFXDelayCall; // 0x14C
	private uint m_CloseDelayCall; // 0x150
	private bool m_HasStarted; // 0x154
	private bool m_IsAutoCloseTimerShowing; // 0x155
	private bool m_SurveyAutoCloseStarted; // 0x156
	private float m_AutoCloseDuration; // 0x158
	private float m_AutoCloseElapsedTime; // 0x15C
	private int m_LastAutoCloseDisplaySeconds; // 0x160
	private bool m_HasExpired; // 0x164

	// Methods

	// RVA: 0x24A5340 Offset: 0x24A5340 VA: 0x24A5340
	public static ResourceID GetResourceID() { }

	// RVA: 0x24A53F4 Offset: 0x24A53F4 VA: 0x24A53F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24A5EFC Offset: 0x24A5EFC VA: 0x24A5EFC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x24A66EC Offset: 0x24A66EC VA: 0x24A66EC Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x24A674C Offset: 0x24A674C VA: 0x24A674C
	private void Update() { }

	// RVA: 0x24A4D44 Offset: 0x24A4D44 VA: 0x24A4D44
	public bool SetData(EQuickFeedbackTriggerScene scene, uint gameMode, uint matchMode) { }

	// RVA: 0x24A5174 Offset: 0x24A5174 VA: 0x24A5174
	public void SetContentDepth(int depth) { }

	// RVA: 0x24A69C4 Offset: 0x24A69C4 VA: 0x24A69C4
	private bool SetDataInternal(EQuickFeedbackTriggerScene scene, uint gameMode, uint matchMode, bool ensureDataReady, bool recordPopupShown) { }

	// RVA: 0x24A6F9C Offset: 0x24A6F9C VA: 0x24A6F9C
	private void PlayInAnimation() { }

	// RVA: 0x24A5994 Offset: 0x24A5994 VA: 0x24A5994
	private void BuildScoreItems() { }

	// RVA: 0x24A6BC4 Offset: 0x24A6BC4 VA: 0x24A6BC4
	private void RefreshCurrentQuestion() { }

	// RVA: 0x24A76DC Offset: 0x24A76DC VA: 0x24A76DC
	private void OnClickScore(int score) { }

	// RVA: 0x24A7D34 Offset: 0x24A7D34 VA: 0x24A7D34
	private void OnClickYes() { }

	// RVA: 0x24A7DCC Offset: 0x24A7DCC VA: 0x24A7DCC
	private void OnClickNo() { }

	// RVA: 0x24A7A98 Offset: 0x24A7A98 VA: 0x24A7A98
	private void StartAnswerVFXAndSubmit(int answerValue, UIHudMatchResultInstantSurveyScoreItemController scoreItemCtrl, GameObject optionUIFX) { }

	// RVA: 0x24A7E64 Offset: 0x24A7E64 VA: 0x24A7E64
	private bool RecordCurrentQuestionAnswer(int answerValue) { }

	// RVA: 0x24A80D0 Offset: 0x24A80D0 VA: 0x24A80D0
	private void MoveToNextQuestionAfterAnswer() { }

	// RVA: 0x24A7208 Offset: 0x24A7208 VA: 0x24A7208
	private void ShowFinish() { }

	// RVA: 0x24A8414 Offset: 0x24A8414 VA: 0x24A8414
	private void OnClickClose() { }

	// RVA: 0x24A4EBC Offset: 0x24A4EBC VA: 0x24A4EBC
	public void OnTipsBoxClose() { }

	// RVA: 0x24A8474 Offset: 0x24A8474 VA: 0x24A8474
	private void PlayOutAnimation() { }

	// RVA: 0x24A86D8 Offset: 0x24A86D8 VA: 0x24A86D8
	private void CloseSelfOrParentBox() { }

	// RVA: 0x24A5854 Offset: 0x24A5854 VA: 0x24A5854
	private void SetSurveyMaskActive(bool active) { }

	// RVA: 0x24A74F4 Offset: 0x24A74F4 VA: 0x24A74F4
	private void ScheduleNoAnswerAutoClose(QuickFeedbackQuestDesc question) { }

	// RVA: 0x24A60BC Offset: 0x24A60BC VA: 0x24A60BC
	private void CancelAutoClose() { }

	// RVA: 0x24A61B8 Offset: 0x24A61B8 VA: 0x24A61B8
	private void CancelAnswerVFXDelay() { }

	// RVA: 0x24A62A8 Offset: 0x24A62A8 VA: 0x24A62A8
	private void CancelCloseDelay() { }

	// RVA: 0x24A8810 Offset: 0x24A8810 VA: 0x24A8810
	private void StartAutoCloseTimer(float duration) { }

	// RVA: 0x24A5E38 Offset: 0x24A5E38 VA: 0x24A5E38
	private void StopAutoCloseTimer() { }

	// RVA: 0x24A67E8 Offset: 0x24A67E8 VA: 0x24A67E8
	private void RefreshAutoCloseTimer() { }

	// RVA: 0x24A8900 Offset: 0x24A8900 VA: 0x24A8900
	private int GetAutoCloseDisplaySeconds() { }

	// RVA: 0x24A5C7C Offset: 0x24A5C7C VA: 0x24A5C7C
	private void StopAnswerVFX() { }

	// RVA: 0x24A8308 Offset: 0x24A8308 VA: 0x24A8308
	private static void PlayVFX(VFXCreateHelper helper) { }

	// RVA: 0x24A89D4 Offset: 0x24A89D4 VA: 0x24A89D4
	private static void StopVFX(VFXCreateHelper helper) { }

	// RVA: 0x24A7FC4 Offset: 0x24A7FC4 VA: 0x24A7FC4
	private static void PlayUIFX(GameObject uiFX) { }

	// RVA: 0x24A8BAC Offset: 0x24A8BAC VA: 0x24A8BAC
	private static void StopUIFX(GameObject uiFX) { }

	// RVA: 0x24A81A0 Offset: 0x24A81A0 VA: 0x24A81A0
	private void RecordQuestionAnswer(QuickFeedbackQuestDesc question, int answerValue) { }

	// RVA: 0x24A63A0 Offset: 0x24A63A0 VA: 0x24A63A0
	private void SendCurrentSessionLog() { }

	// RVA: 0x24A8CA0 Offset: 0x24A8CA0 VA: 0x24A8CA0
	private uint GetCurrentStageForLog() { }

	// RVA: 0x24A8D18 Offset: 0x24A8D18 VA: 0x24A8D18
	private ulong GetCurrentMatchIdForLog() { }

	// RVA: 0x24A8E30 Offset: 0x24A8E30 VA: 0x24A8E30
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x24A8F90 Offset: 0x24A8F90 VA: 0x24A8F90
	private void <StartAnswerVFXAndSubmit>b__42_0() { }

	[CompilerGenerated]
	// RVA: 0x24A8FA4 Offset: 0x24A8FA4 VA: 0x24A8FA4
	private void <PlayOutAnimation>b__48_0() { }

	[CompilerGenerated]
	// RVA: 0x24A8FAC Offset: 0x24A8FAC VA: 0x24A8FAC
	private void <ScheduleNoAnswerAutoClose>b__51_0() { }

	// RVA: 0x24A8FC4 Offset: 0x24A8FC4 VA: 0x24A8FC4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24A8FCC Offset: 0x24A8FCC VA: 0x24A8FCC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x24A8FD4 Offset: 0x24A8FD4 VA: 0x24A8FD4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
