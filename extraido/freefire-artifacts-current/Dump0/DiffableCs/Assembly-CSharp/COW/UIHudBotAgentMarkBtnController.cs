// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBotAgentMarkBtnController : UIBaseController // TypeDefIndex: 21178
{

	// Fields
	private UIHudBotAgentMarkBtnView m_View; // 0xB0
	private List<BotAgentQuestionItem> m_AskTemplates; // 0xB8
	private List<BotAgentQuestionItem> m_StaticQuestions; // 0xC0
	private Dictionary<int, List<BotAgentQuestionItem>> m_ConditionalQuestionsMap; // 0xC8
	private static readonly Dictionary<string, int> ACTION_SHOW_CONDITIONS; // 0x0
	private DHJOIFHDDBJ m_AIDragCondition_LevelObject; // 0xD0
	private bool m_QuestionsInited; // 0xD8
	private UIClickMask m_ClickMask; // 0xE0
	private UserControlHandler m_LocalPlayerUserControlHandler; // 0xE8
	private bool m_IsPressed; // 0xF0
	private bool m_CanDrag; // 0xF1
	private float m_CurDragCD; // 0xF4
	private float m_TotalDragCD; // 0xF8
	private UIWidget m_Widget; // 0x100
	private bool m_IsSpectating; // 0x108
	private Vector3 m_PositionDragEnd; // 0x10C
	private LineRenderer m_Render; // 0x118
	private Camera m_Camera; // 0x120
	private Vector3[] m_PosList; // 0x128
	private UIHudBotAgentMarkBtnController.BtnState m_BtnState; // 0x130
	private bool m_GlobalTouchEnd; // 0x134
	private BotAgentPinMarkReceiver m_currPinMarkReceiver; // 0x138
	private const int LABEL_MARGIN = 24;
	private float m_StartTime; // 0x140
	private Vector3 m_BubblePos; // 0x144
	private Vector3 m_TopLeftCtrlPanelPos; // 0x150
	private Vector3 m_BottomLeftCtrlPanelPos; // 0x15C
	private Vector3 m_TopRightCtrlPanelPos; // 0x168
	private Vector3 m_BottomRightCtrlPanelPos; // 0x174
	private Vector3 m_CurrentCtrlPanelPos; // 0x180
	private int m_Quadrant; // 0x18C
	private bool m_HasCalPanelBounds; // 0x190
	private float m_NextValidManualTriggerTime; // 0x194
	private float m_TotalManualCD; // 0x198

	// Methods

	// RVA: 0x343FD18 Offset: 0x343FD18 VA: 0x343FD18
	public static ResourceID GetResourceID() { }

	// RVA: 0x343FDCC Offset: 0x343FDCC VA: 0x343FDCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x343FF48 Offset: 0x343FF48 VA: 0x343FF48 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x3440B14 Offset: 0x3440B14 VA: 0x3440B14 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34410A0 Offset: 0x34410A0 VA: 0x34410A0
	private void OnLocalPlayerDead() { }

	// RVA: 0x3441100 Offset: 0x3441100 VA: 0x3441100
	private void EnterSpectatorMode() { }

	// RVA: 0x344120C Offset: 0x344120C VA: 0x344120C
	private void ExitSpectatorMode() { }

	// RVA: 0x344129C Offset: 0x344129C VA: 0x344129C
	private void OnLocalPlayerRevive() { }

	// RVA: 0x3441314 Offset: 0x3441314 VA: 0x3441314
	private void TryAddClickMask() { }

	// RVA: 0x344101C Offset: 0x344101C VA: 0x344101C
	private void TryRemoveClickMask() { }

	// RVA: 0x34414B8 Offset: 0x34414B8 VA: 0x34414B8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x344170C Offset: 0x344170C VA: 0x344170C
	private void TryInitQuestions() { }

	// RVA: 0x3441E34 Offset: 0x3441E34 VA: 0x3441E34
	private int GetQuestionConditionType(string actionType) { }

	// RVA: 0x3441F9C Offset: 0x3441F9C VA: 0x3441F9C
	private void OnShowText(string text_) { }

	[IteratorStateMachine]
	// RVA: 0x344219C Offset: 0x344219C VA: 0x344219C
	protected IEnumerator CheckAndHideUI() { }

	// RVA: 0x3442278 Offset: 0x3442278 VA: 0x3442278
	private void OnSettingBotAgentChanged() { }

	// RVA: 0x3442320 Offset: 0x3442320 VA: 0x3442320
	private void OnSettingBotAgentCSChanged() { }

	// RVA: 0x34423C8 Offset: 0x34423C8 VA: 0x34423C8
	private void OnOneClick(GameObject go) { }

	// RVA: 0x3442BA0 Offset: 0x3442BA0 VA: 0x3442BA0
	private void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x3442F0C Offset: 0x3442F0C VA: 0x3442F0C
	private void UpdateUIPos() { }

	// RVA: 0x34430CC Offset: 0x34430CC VA: 0x34430CC
	private void CalCtrlPanelAndBubblePos() { }

	[IteratorStateMachine]
	// RVA: 0x3442AF0 Offset: 0x3442AF0 VA: 0x3442AF0
	private IEnumerator TryCalPanelBounds() { }

	// RVA: 0x34415F8 Offset: 0x34415F8 VA: 0x34415F8
	private void UpdateAxisTouchingThroughAreaByVisibility(bool visible) { }

	// RVA: 0x34431F4 Offset: 0x34431F4 VA: 0x34431F4
	private void OnDragStart(GameObject go) { }

	// RVA: 0x34433D8 Offset: 0x34433D8 VA: 0x34433D8
	private void OnDragEnd(GameObject go) { }

	// RVA: 0x3443C64 Offset: 0x3443C64 VA: 0x3443C64
	private void OnCloseBtnClick() { }

	// RVA: 0x3443F7C Offset: 0x3443F7C VA: 0x3443F7C
	private void OnVolumeSliderChange() { }

	// RVA: 0x344263C Offset: 0x344263C VA: 0x344263C
	private void RefreshUI() { }

	// RVA: 0x34442E0 Offset: 0x34442E0 VA: 0x34442E0
	private void OnRouletteGlobalTouchEnd(int value) { }

	// RVA: 0x3444354 Offset: 0x3444354 VA: 0x3444354
	private void Update() { }

	// RVA: 0x344443C Offset: 0x344443C VA: 0x344443C
	private void UpdateRolette() { }

	// RVA: 0x3443484 Offset: 0x3443484 VA: 0x3443484
	private bool IsHoverSelf() { }

	// RVA: 0x3440E24 Offset: 0x3440E24 VA: 0x3440E24
	private void StopDrag() { }

	// RVA: 0x3440894 Offset: 0x3440894 VA: 0x3440894
	private void UpdateDragIconState(UIHudBotAgentMarkBtnController.BtnState state) { }

	// RVA: 0x34409D4 Offset: 0x34409D4 VA: 0x34409D4
	private void SetModeNameLabel() { }

	// RVA: 0x344368C Offset: 0x344368C VA: 0x344368C
	private void TryRequestMarkItem(Vector3 screenPos) { }

	// RVA: 0x3442DB0 Offset: 0x3442DB0 VA: 0x3442DB0
	private UserControlHandler GetLocalPlayerUserControlHandler() { }

	// RVA: 0x3444A8C Offset: 0x3444A8C VA: 0x3444A8C
	private BotAgentPinMarkReceiver GetBotAgentPinMarkReceiver(Vector3 screenPos) { }

	// RVA: 0x3444C10 Offset: 0x3444C10 VA: 0x3444C10
	private uint GetTraceFlagWithCurrentGame() { }

	// RVA: 0x3444D9C Offset: 0x3444D9C VA: 0x3444D9C
	private DHJOIFHDDBJ GetAIDragCondition_LevelObject() { }

	// RVA: 0x3444F3C Offset: 0x3444F3C VA: 0x3444F3C
	public void OnItemClicked(string actionType) { }

	// RVA: 0x3445214 Offset: 0x3445214 VA: 0x3445214
	private bool IsInCD() { }

	// RVA: 0x3442788 Offset: 0x3442788 VA: 0x3442788
	private void UpdateConditionalQuestions() { }

	// RVA: 0x3445294 Offset: 0x3445294 VA: 0x3445294
	private bool GetConditionState(int conditionType) { }

	// RVA: 0x3445394 Offset: 0x3445394 VA: 0x3445394
	private bool CheckHasRevivableTeammate() { }

	// RVA: 0x34455E0 Offset: 0x34455E0 VA: 0x34455E0
	public void OnTutorialTrigger() { }

	// RVA: 0x3443320 Offset: 0x3443320 VA: 0x3443320
	public void StopTutorial() { }

	// RVA: 0x34456F4 Offset: 0x34456F4 VA: 0x34456F4
	public void .ctor() { }

	// RVA: 0x3445914 Offset: 0x3445914 VA: 0x3445914
	private static void .cctor() { }

	// RVA: 0x34459EC Offset: 0x34459EC VA: 0x34459EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34459F4 Offset: 0x34459F4 VA: 0x34459F4
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x34459FC Offset: 0x34459FC VA: 0x34459FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3445A04 Offset: 0x3445A04 VA: 0x3445A04
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum BtnState // TypeDefIndex: 21174
{

	// Fields
	public int value__; // 0x0
	public const UIHudBotAgentMarkBtnController.BtnState Normal = 0;
	public const UIHudBotAgentMarkBtnController.BtnState Cancel = 1;
	public const UIHudBotAgentMarkBtnController.BtnState CancelActive = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum QuestionShowConditionType // TypeDefIndex: 21175
{

	// Fields
	public int value__; // 0x0
	public const UIHudBotAgentMarkBtnController.QuestionShowConditionType Static = 0;
	public const UIHudBotAgentMarkBtnController.QuestionShowConditionType DynamicTeammateDead = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CheckAndHideUI>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21176
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBotAgentMarkBtnController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x344224C Offset: 0x344224C VA: 0x344224C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3445A0C Offset: 0x3445A0C VA: 0x3445A0C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3445A10 Offset: 0x3445A10 VA: 0x3445A10 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3445DEC Offset: 0x3445DEC VA: 0x3445DEC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3445DF4 Offset: 0x3445DF4 VA: 0x3445DF4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3445E34 Offset: 0x3445E34 VA: 0x3445E34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TryCalPanelBounds>d__55 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21177
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBotAgentMarkBtnController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x34431C8 Offset: 0x34431C8 VA: 0x34431C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3445E3C Offset: 0x3445E3C VA: 0x3445E3C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3445E40 Offset: 0x3445E40 VA: 0x3445E40 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3445F50 Offset: 0x3445F50 VA: 0x3445F50 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3445F58 Offset: 0x3445F58 VA: 0x3445F58 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3445F98 Offset: 0x3445F98 VA: 0x3445F98 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
