// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudReplayCtrlController : UIBaseController // TypeDefIndex: 21895
{

	// Fields
	private UIHudReplayCtrlView m_View; // 0xB0
	private MobileReplayManager m_ReplayMgr; // 0xB8
	private StringBuilder m_StrBuilder; // 0xC0
	private TimeSpan m_TimeSpan; // 0xC8
	private string m_TotalTime; // 0xD0
	private uint m_TickCount; // 0xD8
	private readonly List<uint> REPLAY_EVENT_LIST; // 0xE0
	private List<UIHudReplayCtrlController.ReplayEventTagIcon> tagIcons; // 0xE8
	private const string UIReplaySafeZoneIcon = "FF_UI_Replay_Round";
	private const string UIReplayRoundIcon = "FF_UI_Replay_Round";
	private const string UIReplayKillIcon = "UI_Replay_KillShots";
	private const string UIReplayKillIconIndia = "UI_Replay_KillShots_India";
	private const string UIReplayDeathIcon = "UI_Replay_DeathShot";
	private bool m_NeedUpdateProgress; // 0xF0
	private Vector3 m_TopLeftPos; // 0xF4
	private Vector3 m_TopRightPos; // 0x100
	private bool m_IsScreenPressed; // 0x10C
	private bool m_Show; // 0x10D
	private uint m_DelayCallID; // 0x110
	private uint m_HighlightVFXDelayCall; // 0x114
	private bool m_HighlightOver; // 0x118
	private uint m_DelayHighlightCallId; // 0x11C
	private UIHudHighLightNewSettingCtrlController settingCtrl; // 0x120
	private const string Level0Spped = "1 x";
	private const string Level1Spped = "2 x";
	private const string Level2Spped = "4 x";
	private const string Level3Spped = "8 x";
	private float m_AcculatedTime; // 0x128
	private int m_CountDownLabelTime; // 0x12C
	private float m_ConstCountDownLabelTime; // 0x130
	private bool m_CanCountDown; // 0x134
	private RenderTexture m_PlayerAvatarRenderTexture; // 0x138
	private UIMatchResultShare3D m_Share3D; // 0x140
	private AvatarManager m_AvatarManager; // 0x148
	private bool m_originalShadowEnabled; // 0x150
	private bool m_IsLocalPlayerAvatarReady; // 0x151
	private bool m_GetHighlightEvent; // 0x152
	private bool[] m_CDNLoadSuccess; // 0x158
	private Coroutine m_LoadCDNSuccessCoroutine; // 0x160

	// Methods

	// RVA: 0x383999C Offset: 0x383999C VA: 0x383999C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3839A48 Offset: 0x3839A48 VA: 0x3839A48 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x383AC68 Offset: 0x383AC68 VA: 0x383AC68
	private void WarmingAnim() { }

	// RVA: 0x383BD28 Offset: 0x383BD28 VA: 0x383BD28 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x383C288 Offset: 0x383C288 VA: 0x383C288
	private void DelayShowSingleHighlight() { }

	// RVA: 0x383C3F8 Offset: 0x383C3F8 VA: 0x383C3F8
	private void SetCountDownView() { }

	// RVA: 0x383C534 Offset: 0x383C534 VA: 0x383C534 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x383AD50 Offset: 0x383AD50 VA: 0x383AD50
	private void InitGameEvent() { }

	// RVA: 0x383CB2C Offset: 0x383CB2C VA: 0x383CB2C
	private static string GetReplayKillIcon() { }

	// RVA: 0x383CC0C Offset: 0x383CC0C VA: 0x383CC0C
	private void OnMinusSpeed() { }

	// RVA: 0x383CCFC Offset: 0x383CCFC VA: 0x383CCFC
	private void OnPlusSpeed() { }

	// RVA: 0x383CDEC Offset: 0x383CDEC VA: 0x383CDEC
	private void OnExitClick() { }

	// RVA: 0x383D0D8 Offset: 0x383D0D8 VA: 0x383D0D8
	private void OnResetClick() { }

	// RVA: 0x383D3C4 Offset: 0x383D3C4 VA: 0x383D3C4
	private CandidateReporteeData CreateCandidateReporteeData(MatchStats matchStats, string name, ulong accountId, HMGPJFPFGNN playerID, CandidateReporteeType type) { }

	[IDTag(1)]
	// RVA: 0x383D584 Offset: 0x383D584 VA: 0x383D584
	private TeammateStats FindReporteeStats(MatchStats matchStats, ulong accountId) { }

	[IDTag(0)]
	// RVA: 0x383D638 Offset: 0x383D638 VA: 0x383D638
	private TeammateStats FindReporteeStats(List<TeammateStats> stats, ulong accountId) { }

	// RVA: 0x383D7EC Offset: 0x383D7EC VA: 0x383D7EC
	private void OnReportBtnClick() { }

	// RVA: 0x383E348 Offset: 0x383E348 VA: 0x383E348
	private static bool IsReporteeAlreadyReported(ulong matchId, ulong accountId) { }

	// RVA: 0x383E484 Offset: 0x383E484 VA: 0x383E484
	private static bool HasAnyPotentialReportees(MatchStats stats) { }

	// RVA: 0x383E780 Offset: 0x383E780 VA: 0x383E780
	private void OnToggleClick() { }

	// RVA: 0x383E8DC Offset: 0x383E8DC VA: 0x383E8DC
	private void OnHighLightSettingClick() { }

	// RVA: 0x383BDA4 Offset: 0x383BDA4 VA: 0x383BDA4
	private void SetHighlightUI() { }

	// RVA: 0x383F078 Offset: 0x383F078 VA: 0x383F078
	private void OnHighlightClick() { }

	// RVA: 0x383F64C Offset: 0x383F64C VA: 0x383F64C
	private void OnOverlookCamBtnClick() { }

	// RVA: 0x383F454 Offset: 0x383F454 VA: 0x383F454
	private void OnNormalCamBtnClick() { }

	// RVA: 0x383F9B8 Offset: 0x383F9B8 VA: 0x383F9B8
	private void OnSliderChangedManually() { }

	// RVA: 0x383FF98 Offset: 0x383FF98 VA: 0x383FF98
	private void StartReloadCor(float timeRatio) { }

	[IteratorStateMachine]
	// RVA: 0x3840020 Offset: 0x3840020 VA: 0x3840020
	private IEnumerator ReloadWithPic(float timeRatio) { }

	// RVA: 0x383FD8C Offset: 0x383FD8C VA: 0x383FD8C
	private MobileReplayEvent FindNearestEventByTime(float targetTime) { }

	// RVA: 0x38400DC Offset: 0x38400DC VA: 0x38400DC
	private void OnChange() { }

	// RVA: 0x383C0B0 Offset: 0x383C0B0 VA: 0x383C0B0
	private void StartHide() { }

	// RVA: 0x38403B0 Offset: 0x38403B0 VA: 0x38403B0
	private void CancelHideDelayCall() { }

	// RVA: 0x384046C Offset: 0x384046C VA: 0x384046C
	private void OnPlaySpeedChanged(int level) { }

	[IDTag(1)]
	// RVA: 0x384055C Offset: 0x384055C VA: 0x384055C
	private void OnStartHighlightVFX() { }

	[IDTag(0)]
	// RVA: 0x383E9CC Offset: 0x383E9CC VA: 0x383E9CC
	private void OnStartHighlightVFX(object[] data) { }

	// RVA: 0x383CA70 Offset: 0x383CA70 VA: 0x383CA70
	private void CancelHighlightVFXDelayCall() { }

	// RVA: 0x3840AC4 Offset: 0x3840AC4 VA: 0x3840AC4
	private void HideHighlightVFXOverlay() { }

	// RVA: 0x3840BAC Offset: 0x3840BAC VA: 0x3840BAC
	private void OnHighlightOverCallback() { }

	// RVA: 0x3840CBC Offset: 0x3840CBC VA: 0x3840CBC
	private void OnHighlightEventClick() { }

	// RVA: 0x3840D1C Offset: 0x3840D1C VA: 0x3840D1C
	private void OnReplayPressStateChanged(bool isPressed) { }

	// RVA: 0x3840E94 Offset: 0x3840E94 VA: 0x3840E94
	public void StartRecord() { }

	// RVA: 0x3840F84 Offset: 0x3840F84 VA: 0x3840F84
	private void OnStartRecordCallback(bool result, string message) { }

	// RVA: 0x3841054 Offset: 0x3841054 VA: 0x3841054
	private void OnVideoRecordStopCallback(ReplayKitVideoInfo ctx) { }

	// RVA: 0x38410D0 Offset: 0x38410D0 VA: 0x38410D0
	private void Update() { }

	// RVA: 0x38414F4 Offset: 0x38414F4 VA: 0x38414F4
	private void UpdateRoundBtn() { }

	// RVA: 0x3841798 Offset: 0x3841798 VA: 0x3841798
	private void OnHudReplayStartHide() { }

	// RVA: 0x38417F8 Offset: 0x38417F8 VA: 0x38417F8
	private void LoadStartHighlightCDNAd() { }

	// RVA: 0x38405C0 Offset: 0x38405C0 VA: 0x38405C0
	private void LoadInternalHighlightCDNAd() { }

	// RVA: 0x3841D90 Offset: 0x3841D90 VA: 0x3841D90
	private void LoadCDNSuccessCallback(uint subType) { }

	// RVA: 0x3841E18 Offset: 0x3841E18 VA: 0x3841E18
	public bool IsLocalPlayerAvatarReady() { }

	// RVA: 0x383B594 Offset: 0x383B594 VA: 0x383B594
	private void InitPlayerAvatarTexture() { }

	// RVA: 0x3841E70 Offset: 0x3841E70 VA: 0x3841E70
	private void StartRenderPlayerAvatar() { }

	// RVA: 0x3842B88 Offset: 0x3842B88 VA: 0x3842B88
	private void RerenderAfterUMAChanged(UMAData data) { }

	[IteratorStateMachine]
	// RVA: 0x3842CA8 Offset: 0x3842CA8 VA: 0x3842CA8
	protected IEnumerator RerenderAvatar() { }

	// RVA: 0x3842D5C Offset: 0x3842D5C VA: 0x3842D5C
	private void OnPlayerAvatarRerender() { }

	[IteratorStateMachine]
	// RVA: 0x3842E1C Offset: 0x3842E1C VA: 0x3842E1C
	private IEnumerator OnRenderFinished() { }

	// RVA: 0x3842ED0 Offset: 0x3842ED0 VA: 0x3842ED0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3843140 Offset: 0x3843140 VA: 0x3843140
	private void <OnUIInit>b__42_0() { }

	[CompilerGenerated]
	// RVA: 0x384314C Offset: 0x384314C VA: 0x384314C
	private void <DelayShowSingleHighlight>b__45_0() { }

	[CompilerGenerated]
	// RVA: 0x3843180 Offset: 0x3843180 VA: 0x3843180
	private void <StartHide>b__71_0() { }

	[CompilerGenerated]
	// RVA: 0x38431D4 Offset: 0x38431D4 VA: 0x38431D4
	private void <OnStartHighlightVFX>b__75_0() { }

	[CompilerGenerated]
	// RVA: 0x38431DC Offset: 0x38431DC VA: 0x38431DC
	private void <LoadStartHighlightCDNAd>b__87_0() { }

	[CompilerGenerated]
	// RVA: 0x384325C Offset: 0x384325C VA: 0x384325C
	private void <LoadStartHighlightCDNAd>b__87_1() { }

	[CompilerGenerated]
	// RVA: 0x38432DC Offset: 0x38432DC VA: 0x38432DC
	private void <LoadStartHighlightCDNAd>b__87_2() { }

	[CompilerGenerated]
	// RVA: 0x384335C Offset: 0x384335C VA: 0x384335C
	private void <LoadStartHighlightCDNAd>b__87_3() { }

	[CompilerGenerated]
	// RVA: 0x38433DC Offset: 0x38433DC VA: 0x38433DC
	private void <LoadStartHighlightCDNAd>b__87_4() { }

	[CompilerGenerated]
	// RVA: 0x384345C Offset: 0x384345C VA: 0x384345C
	private void <LoadInternalHighlightCDNAd>b__88_0() { }

	[CompilerGenerated]
	// RVA: 0x38434DC Offset: 0x38434DC VA: 0x38434DC
	private void <LoadInternalHighlightCDNAd>b__88_1() { }

	[CompilerGenerated]
	// RVA: 0x384355C Offset: 0x384355C VA: 0x384355C
	private void <LoadInternalHighlightCDNAd>b__88_2() { }

	[CompilerGenerated]
	// RVA: 0x38435DC Offset: 0x38435DC VA: 0x38435DC
	private void <LoadInternalHighlightCDNAd>b__88_3() { }

	// RVA: 0x384365C Offset: 0x384365C VA: 0x384365C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3843664 Offset: 0x3843664 VA: 0x3843664
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x384366C Offset: 0x384366C VA: 0x384366C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HighlightCDNAdSubType // TypeDefIndex: 21889
{

	// Fields
	public int value__; // 0x0
	public const UIHudReplayCtrlController.HighlightCDNAdSubType None = 0;
	public const UIHudReplayCtrlController.HighlightCDNAdSubType FF_Ui_Replay_Highlight = 1;
	public const UIHudReplayCtrlController.HighlightCDNAdSubType FF_Ui_Replay_Mvp_Bg_left01 = 2;
	public const UIHudReplayCtrlController.HighlightCDNAdSubType FF_Ui_Replay_Mvp_Bg_left02 = 3;
	public const UIHudReplayCtrlController.HighlightCDNAdSubType FF_Ui_Replay_Mvp_Bg_new01 = 4;
	public const UIHudReplayCtrlController.HighlightCDNAdSubType FF_Ui_Replay_Mvp_Bg_right01 = 5;
	public const UIHudReplayCtrlController.HighlightCDNAdSubType FF_Ui_Replay_Mvp_Bg_right02 = 6;
	public const UIHudReplayCtrlController.HighlightCDNAdSubType FF_Ui_Replay_Mvp_end_Bg01 = 7;
	public const UIHudReplayCtrlController.HighlightCDNAdSubType FF_Ui_Replay_Mvp_end_Bg02 = 8;
	public const UIHudReplayCtrlController.HighlightCDNAdSubType FF_Ui_Replay_Mvp_end_Bg03 = 9;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ReplayEventTagIcon // TypeDefIndex: 21890
{

	// Fields
	private GameObject go; // 0x10
	private UIButton button; // 0x18
	private BoxCollider boxCollider; // 0x20
	private UISprite icon; // 0x28
	private float ftime; // 0x30
	private bool mbTimeEvent; // 0x34

	// Methods

	// RVA: 0x3843674 Offset: 0x3843674 VA: 0x3843674
	public void .ctor(GameObject sprite, Transform parent, string spriteName, Vector3 localPosition, float time, bool result) { }

	// RVA: 0x38439A4 Offset: 0x38439A4 VA: 0x38439A4
	private void OnClick() { }

	// RVA: 0x3843D30 Offset: 0x3843D30 VA: 0x3843D30
	public void Clear() { }

	// RVA: 0x3843F08 Offset: 0x3843F08 VA: 0x3843F08
	public void SetButtonEnabled(bool enabled) { }

	// RVA: 0x3844098 Offset: 0x3844098 VA: 0x3844098
	public float GetTime() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21891
{

	// Fields
	public static readonly UIHudReplayCtrlController.<>c <>9; // 0x0
	public static Action <>9__52_0; // 0x8
	public static Action <>9__53_0; // 0x10
	public static UIUtils.OnSavedScreenshot <>9__68_0; // 0x18

	// Methods

	// RVA: 0x38440F8 Offset: 0x38440F8 VA: 0x38440F8
	private static void .cctor() { }

	// RVA: 0x384415C Offset: 0x384415C VA: 0x384415C
	public void .ctor() { }

	// RVA: 0x3844164 Offset: 0x3844164 VA: 0x3844164
	internal void <OnExitClick>b__52_0() { }

	// RVA: 0x3844270 Offset: 0x3844270 VA: 0x3844270
	internal void <OnResetClick>b__53_0() { }

	// RVA: 0x3844358 Offset: 0x3844358 VA: 0x3844358
	internal void <ReloadWithPic>b__68_0(bool saved, Texture2D screenshot) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnRenderFinished>d__96 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21892
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudReplayCtrlController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x384435C Offset: 0x384435C VA: 0x384435C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3844388 Offset: 0x3844388 VA: 0x3844388 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x384438C Offset: 0x384438C VA: 0x384438C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x384463C Offset: 0x384463C VA: 0x384463C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3844644 Offset: 0x3844644 VA: 0x3844644 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3844684 Offset: 0x3844684 VA: 0x3844684 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ReloadWithPic>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21893
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float timeRatio; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x384468C Offset: 0x384468C VA: 0x384468C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x38446B8 Offset: 0x38446B8 VA: 0x38446B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x38446BC Offset: 0x38446BC VA: 0x38446BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3844984 Offset: 0x3844984 VA: 0x3844984 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x384498C Offset: 0x384498C VA: 0x384498C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x38449CC Offset: 0x38449CC VA: 0x38449CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RerenderAvatar>d__94 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21894
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudReplayCtrlController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x38449D4 Offset: 0x38449D4 VA: 0x38449D4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3844A00 Offset: 0x3844A00 VA: 0x3844A00 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3844A04 Offset: 0x3844A04 VA: 0x3844A04 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3844A88 Offset: 0x3844A88 VA: 0x3844A88 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3844A90 Offset: 0x3844A90 VA: 0x3844A90 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3844AD0 Offset: 0x3844AD0 VA: 0x3844AD0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
