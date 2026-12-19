// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRematchInvitePopupController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23265
{

	// Fields
	private const string IgnoreTodayKeyPrefix = "RematchInvitePopupIgnore_";
	private const int IgnoreTodayEffectiveDelaySeconds = 30;
	private const char IgnoreTodayValueSeparator = '|';
	private const uint RematchReasonTeamKills = 1;
	private const uint RematchReasonTeamRevives = 2;
	private const uint RematchReasonAvgRating = 3;
	private const uint RematchReasonRankUp = 4;
	private bool m_StartPlayAnimOut; // 0xAA
	private const string ANIM_IN = "UIFX_UIRematchInvitePopup_In";
	private const string ANIM_OUT = "UIFX_UIRematchInvitePopup_Out";
	private const string RematchReasonTeamKillsLocKey = "T_54_D_FIGHTON_REASON1";
	private const string RematchReasonTeamRevivesLocKey = "T_54_D_FIGHTON_REASON2";
	private const string RematchReasonAvgRatingLocKey = "T_54_D_FIGHTON_REASON3";
	private const string RematchReasonRankUpLocKey = "T_54_D_FIGHTON_REASON4";
	private const float PassiveAcceptDuration = 2;
	private const string PassiveAcceptLabelFormat = "Teammates accept {0}s";
	private static readonly Dictionary<uint, string> RematchReasonToLocKey; // 0x0
	private UIRematchInvitePopupView m_View; // 0xB0
	private UIModelGroup m_ModelGroup; // 0xB8
	private Coroutine m_CountDownCoroutine; // 0xC0
	private Coroutine m_PassiveAcceptCoroutine; // 0xC8
	private bool m_IsIgnoreTodaySelected; // 0xD0
	private bool m_PassiveAcceptSnapshotInitialized; // 0xD1
	private bool m_PassiveAcceptStarted; // 0xD2
	private bool m_HasAcceptedTeammateInCurrentGroup; // 0xD3
	private readonly List<UIRematchInvitePlayerItemController> m_PlayerItemCtrls; // 0xD8

	// Methods

	// RVA: 0x3ED3944 Offset: 0x3ED3944 VA: 0x3ED3944
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ED39F8 Offset: 0x3ED39F8 VA: 0x3ED39F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ED43BC Offset: 0x3ED43BC VA: 0x3ED43BC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3ED44CC Offset: 0x3ED44CC VA: 0x3ED44CC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3ED4A20 Offset: 0x3ED4A20 VA: 0x3ED4A20 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3ED4BF0 Offset: 0x3ED4BF0 VA: 0x3ED4BF0
	public void SetViewData() { }

	// RVA: 0x3ED4DC0 Offset: 0x3ED4DC0 VA: 0x3ED4DC0
	public void RefreshUI() { }

	// RVA: 0x3ED60D0 Offset: 0x3ED60D0 VA: 0x3ED60D0
	public static bool IsIgnoreToday() { }

	// RVA: 0x3ED46B8 Offset: 0x3ED46B8 VA: 0x3ED46B8
	private static void SetIgnoreToday() { }

	// RVA: 0x3ED6340 Offset: 0x3ED6340 VA: 0x3ED6340
	private static bool TryParseIgnoreTodayValue(string savedValue, out string ignoreDate, out ulong effectiveFromTimestamp) { }

	// RVA: 0x3ED4834 Offset: 0x3ED4834 VA: 0x3ED4834
	private static void ClearIgnoreToday() { }

	// RVA: 0x3ED6254 Offset: 0x3ED6254 VA: 0x3ED6254
	private static string GetIgnoreTodayKey() { }

	// RVA: 0x3ED5B84 Offset: 0x3ED5B84 VA: 0x3ED5B84
	private void RefreshPlayerItems() { }

	// RVA: 0x3ED4CF4 Offset: 0x3ED4CF4 VA: 0x3ED4CF4
	private void ResetPassiveAcceptState() { }

	// RVA: 0x3ED64AC Offset: 0x3ED64AC VA: 0x3ED64AC
	private void TryStartPassiveAcceptCountdown() { }

	// RVA: 0x3ED5198 Offset: 0x3ED5198 VA: 0x3ED5198
	private void StartPassiveAcceptCountdownAndHideTimer() { }

	[IteratorStateMachine]
	// RVA: 0x3ED65B0 Offset: 0x3ED65B0 VA: 0x3ED65B0
	private IEnumerator PassiveAcceptCountDownCoroutine() { }

	// RVA: 0x3ED499C Offset: 0x3ED499C VA: 0x3ED499C
	private void StopPassiveAcceptCountdown() { }

	// RVA: 0x3ED411C Offset: 0x3ED411C VA: 0x3ED411C
	private void SetPassiveAcceptVisible(bool visible) { }

	// RVA: 0x3ED6684 Offset: 0x3ED6684 VA: 0x3ED6684
	private void RefreshPassiveAcceptLabel(int remainingSeconds) { }

	// RVA: 0x3ED4EE4 Offset: 0x3ED4EE4 VA: 0x3ED4EE4
	private bool HasAcceptedTeammateInCurrentGroup() { }

	// RVA: 0x3ED5684 Offset: 0x3ED5684 VA: 0x3ED5684
	private string GetRematchReasonText() { }

	// RVA: 0x3ED52AC Offset: 0x3ED52AC VA: 0x3ED52AC
	private void StartCountDownUpdate() { }

	// RVA: 0x3ED4918 Offset: 0x3ED4918 VA: 0x3ED4918
	private void StopCountDownUpdate() { }

	[IteratorStateMachine]
	// RVA: 0x3ED67E0 Offset: 0x3ED67E0 VA: 0x3ED67E0
	private IEnumerator CountDownUpdateCoroutine() { }

	// RVA: 0x3ED68B4 Offset: 0x3ED68B4 VA: 0x3ED68B4
	private void OnAcceptBtnClick() { }

	// RVA: 0x3ED53B8 Offset: 0x3ED53B8 VA: 0x3ED53B8
	public void PlayOutAnim() { }

	// RVA: 0x3ED6C78 Offset: 0x3ED6C78 VA: 0x3ED6C78
	private void OnCloseBtnClick() { }

	// RVA: 0x3ED6CD8 Offset: 0x3ED6CD8 VA: 0x3ED6CD8
	private void RefuseAndClose() { }

	// RVA: 0x3ED69E4 Offset: 0x3ED69E4 VA: 0x3ED69E4
	private bool RequestAcceptRematch() { }

	// RVA: 0x3ED6D4C Offset: 0x3ED6D4C VA: 0x3ED6D4C
	private void RequestQuitRematch(bool needLog) { }

	// RVA: 0x3ED6FC0 Offset: 0x3ED6FC0 VA: 0x3ED6FC0
	private void RefreshQuickMatchState() { }

	// RVA: 0x3ED6934 Offset: 0x3ED6934 VA: 0x3ED6934
	public void SaveIgnoreTodayIfChecked() { }

	// RVA: 0x3ED70B4 Offset: 0x3ED70B4 VA: 0x3ED70B4
	private void OnIgnoreToggleClick() { }

	// RVA: 0x3ED4350 Offset: 0x3ED4350 VA: 0x3ED4350
	private void SetIgnoreTodaySelected(bool selected) { }

	// RVA: 0x3ED7164 Offset: 0x3ED7164 VA: 0x3ED7164
	private void RefreshIgnoreTodayToggleState() { }

	// RVA: 0x3ED7338 Offset: 0x3ED7338 VA: 0x3ED7338
	private void OnSwitchToQuickMatchMode() { }

	// RVA: 0x3ED7398 Offset: 0x3ED7398 VA: 0x3ED7398 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3ED7424 Offset: 0x3ED7424 VA: 0x3ED7424 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3ED754C Offset: 0x3ED754C VA: 0x3ED754C
	public void .ctor() { }

	// RVA: 0x3ED7604 Offset: 0x3ED7604 VA: 0x3ED7604
	private static void .cctor() { }

	// RVA: 0x3ED775C Offset: 0x3ED775C VA: 0x3ED775C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ED7764 Offset: 0x3ED7764 VA: 0x3ED7764
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3ED776C Offset: 0x3ED776C VA: 0x3ED776C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3ED7774 Offset: 0x3ED7774 VA: 0x3ED7774
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CountDownUpdateCoroutine>d__50 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23263
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRematchInvitePopupController <>4__this; // 0x20
	private float <elapsedTime>5__2; // 0x28
	private float <totalTime>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3ED6888 Offset: 0x3ED6888 VA: 0x3ED6888
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3ED777C Offset: 0x3ED777C VA: 0x3ED777C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3ED7780 Offset: 0x3ED7780 VA: 0x3ED7780 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3ED7B28 Offset: 0x3ED7B28 VA: 0x3ED7B28 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3ED7B30 Offset: 0x3ED7B30 VA: 0x3ED7B30 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3ED7B70 Offset: 0x3ED7B70 VA: 0x3ED7B70 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PassiveAcceptCountDownCoroutine>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23264
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRematchInvitePopupController <>4__this; // 0x20
	private float <elapsedTime>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3ED6658 Offset: 0x3ED6658 VA: 0x3ED6658
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3ED7B78 Offset: 0x3ED7B78 VA: 0x3ED7B78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3ED7B7C Offset: 0x3ED7B7C VA: 0x3ED7B7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3ED7CF4 Offset: 0x3ED7CF4 VA: 0x3ED7CF4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3ED7CFC Offset: 0x3ED7CFC VA: 0x3ED7CFC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3ED7D3C Offset: 0x3ED7D3C VA: 0x3ED7D3C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
