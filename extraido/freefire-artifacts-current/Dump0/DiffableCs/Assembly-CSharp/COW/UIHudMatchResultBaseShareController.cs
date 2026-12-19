// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudMatchResultBaseShareController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 21660
{

	// Fields
	protected UIModelMatch m_ModelMatch; // 0xF0
	protected MatchStats m_MatchStats; // 0xF8
	protected MatchIncome m_MatchIncome; // 0x100
	protected ulong m_MatchIdInHistoryRecord; // 0x108
	[CompilerGenerated]
	private EMatchResultIsWin <IsWin>k__BackingField; // 0x110
	protected bool m_UseNewShare; // 0x114
	protected bool m_ScreenshotShareInited; // 0x115
	private string m_ScreenshotFilePath; // 0x118
	private bool m_IsHaveShareFile; // 0x120
	private UIMatchResultScreenshotController.MatchResultScreenshotData m_ScreenShotData; // 0x128
	[CompilerGenerated]
	private bool <IsHonorChallengeShareScreenshot>k__BackingField; // 0x130
	private Coroutine m_AutoReturnToLobbyCor; // 0x138
	private Coroutine m_AutoReturnCommonMatchResultCor; // 0x140
	private bool m_IsShowInFrontEndScene; // 0x148
	private UIHudMatchResultPosterController m_PosterCtrl; // 0x150

	// Properties
	protected EMatchResultIsWin IsWin { get; set; }
	protected bool IsHonorChallengeShareScreenshot { get; set; }
	public bool IsShowInFrontEndScene { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x36EF4FC Offset: 0x36EF4FC VA: 0x36EF4FC
	protected EMatchResultIsWin get_IsWin() { }

	[CompilerGenerated]
	// RVA: 0x36EF504 Offset: 0x36EF504 VA: 0x36EF504
	protected void set_IsWin(EMatchResultIsWin value) { }

	[CompilerGenerated]
	// RVA: 0x36EF50C Offset: 0x36EF50C VA: 0x36EF50C
	protected bool get_IsHonorChallengeShareScreenshot() { }

	[CompilerGenerated]
	// RVA: 0x36EF514 Offset: 0x36EF514 VA: 0x36EF514
	private void set_IsHonorChallengeShareScreenshot(bool value) { }

	// RVA: 0x36EF51C Offset: 0x36EF51C VA: 0x36EF51C
	public bool get_IsShowInFrontEndScene() { }

	// RVA: 0x36EF5EC Offset: 0x36EF5EC VA: 0x36EF5EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36EF844 Offset: 0x36EF844 VA: 0x36EF844 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36EFAE8 Offset: 0x36EFAE8 VA: 0x36EFAE8 Slot: 80
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x36EFB8C Offset: 0x36EFB8C VA: 0x36EFB8C Slot: 81
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x36EFDD0 Offset: 0x36EFDD0 VA: 0x36EFDD0 Slot: 82
	protected virtual void OnMatchStatsChange(MatchStats stats, MatchIncome income) { }

	// RVA: 0x36EFE48 Offset: 0x36EFE48 VA: 0x36EFE48
	protected void InitScreenShotShare(UIButton btn) { }

	// RVA: 0x36EFFBC Offset: 0x36EFFBC VA: 0x36EFFBC
	private void RegisterScreenShotShareEvetns() { }

	// RVA: 0x36EF9C0 Offset: 0x36EF9C0 VA: 0x36EF9C0
	private void UnregisterScreenShotShareEvetns() { }

	// RVA: 0x36F00E4 Offset: 0x36F00E4 VA: 0x36F00E4
	protected void DisableCameraFlareLayer() { }

	// RVA: 0x36F02D0 Offset: 0x36F02D0 VA: 0x36F02D0 Slot: 83
	protected virtual void OnShareBtnClick() { }

	// RVA: 0x36F07D8 Offset: 0x36F07D8 VA: 0x36F07D8
	private void PrepareMatchResultShareImage(Action closeAction) { }

	// RVA: 0x36F0940 Offset: 0x36F0940 VA: 0x36F0940
	public void PrepareShareImage(bool closeWindow, Action closeAction, bool resetCloseWindowOnComplete = true) { }

	// RVA: 0x36F19B4 Offset: 0x36F19B4 VA: 0x36F19B4 Slot: 84
	protected virtual bool NeedAdjustMatchResultPosterCameraDepth() { }

	// RVA: 0x36F1104 Offset: 0x36F1104 VA: 0x36F1104
	private UIUtils.ScreenshotType GetMatchResultScreenshotType() { }

	// RVA: 0x36F11B0 Offset: 0x36F11B0 VA: 0x36F11B0
	private EShareLadderIconType GetMatchResultShareLadderIcon() { }

	// RVA: 0x36F1730 Offset: 0x36F1730 VA: 0x36F1730
	private void MakeShareImage() { }

	// RVA: 0x36F1A10 Offset: 0x36F1A10 VA: 0x36F1A10 Slot: 85
	protected virtual UIMatchResultScreenshotController.MatchResultScreenshotData CreateScreenShotData() { }

	// RVA: 0x36F1BEC Offset: 0x36F1BEC VA: 0x36F1BEC Slot: 86
	protected virtual bool HasDefeater(MatchStats stats) { }

	// RVA: 0x36F1CDC Offset: 0x36F1CDC VA: 0x36F1CDC
	private void OnScreenshotResponse(string screenshotFilePath) { }

	// RVA: 0x36F1860 Offset: 0x36F1860 VA: 0x36F1860
	private void ShowSharePanel() { }

	// RVA: 0x36F1D78 Offset: 0x36F1D78 VA: 0x36F1D78
	protected void InitReturnButton(UIButton btn) { }

	// RVA: 0x36F1E78 Offset: 0x36F1E78 VA: 0x36F1E78 Slot: 87
	protected virtual void ReturnToLobby() { }

	// RVA: 0x36F1FAC Offset: 0x36F1FAC VA: 0x36F1FAC
	protected void StartAutoReturnToLobby(float secs) { }

	// RVA: 0x36F06C8 Offset: 0x36F06C8 VA: 0x36F06C8
	protected void StopAutoReturnToLobby() { }

	// RVA: 0x36F0750 Offset: 0x36F0750 VA: 0x36F0750
	protected void StopAutoReturnToCommonMatchResult() { }

	[IteratorStateMachine]
	// RVA: 0x36F2044 Offset: 0x36F2044 VA: 0x36F2044
	protected IEnumerator WaitAndReturnToLobby(float secs) { }

	// RVA: 0x36F2138 Offset: 0x36F2138 VA: 0x36F2138 Slot: 88
	protected virtual EHighlightDisplayType GetHighlightTipsDisplayType() { }

	// RVA: 0x36F2318 Offset: 0x36F2318 VA: 0x36F2318
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x36F2384 Offset: 0x36F2384 VA: 0x36F2384
	private void <OnShareBtnClick>b__32_0() { }

	// RVA: 0x36F2454 Offset: 0x36F2454 VA: 0x36F2454
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36F245C Offset: 0x36F245C VA: 0x36F245C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21655
{

	// Fields
	public static readonly UIHudMatchResultBaseShareController.<>c <>9; // 0x0
	public static Action <>9__34_0; // 0x8

	// Methods

	// RVA: 0x36F2464 Offset: 0x36F2464 VA: 0x36F2464
	private static void .cctor() { }

	// RVA: 0x36F24C8 Offset: 0x36F24C8 VA: 0x36F24C8
	public void .ctor() { }

	// RVA: 0x36F24D0 Offset: 0x36F24D0 VA: 0x36F24D0
	internal void <PrepareShareImage>b__34_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 21656
{

	// Fields
	public MatchResultHighlightWindowInfo highlightWindowInfo; // 0x10
	public UIHudMatchResultBaseShareController <>4__this; // 0x18

	// Methods

	// RVA: 0x36F0938 Offset: 0x36F0938 VA: 0x36F0938
	public void .ctor() { }

	// RVA: 0x36F254C Offset: 0x36F254C VA: 0x36F254C
	internal void <OnShareBtnClick>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 21657
{

	// Fields
	public UIHudMatchResultBaseShareController <>4__this; // 0x10
	public Action closeAction; // 0x18
	public Action <>9__1; // 0x20

	// Methods

	// RVA: 0x36F10F4 Offset: 0x36F10F4 VA: 0x36F10F4
	public void .ctor() { }

	// RVA: 0x36F2624 Offset: 0x36F2624 VA: 0x36F2624
	internal void <PrepareMatchResultShareImage>b__0() { }

	// RVA: 0x36F2850 Offset: 0x36F2850 VA: 0x36F2850
	internal void <PrepareMatchResultShareImage>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 21658
{

	// Fields
	public UIHudMatchResultBaseShareController <>4__this; // 0x10
	public Action closeAction; // 0x18
	public UIUtils.ScreenshotType screenShotType; // 0x20
	public EShareLadderIconType iconType; // 0x24
	public EventLogger.EventShareMatchResultPosterExtraInfo extraInfo; // 0x28

	// Methods

	// RVA: 0x36F10FC Offset: 0x36F10FC VA: 0x36F10FC
	public void .ctor() { }

	// RVA: 0x36F28EC Offset: 0x36F28EC VA: 0x36F28EC
	internal void <PrepareShareImage>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitAndReturnToLobby>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21659
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float secs; // 0x20
	public UIHudMatchResultBaseShareController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x36F210C Offset: 0x36F210C VA: 0x36F210C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x36F2A50 Offset: 0x36F2A50 VA: 0x36F2A50 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x36F2A54 Offset: 0x36F2A54 VA: 0x36F2A54 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x36F2B30 Offset: 0x36F2B30 VA: 0x36F2B30 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x36F2B38 Offset: 0x36F2B38 VA: 0x36F2B38 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x36F2B78 Offset: 0x36F2B78 VA: 0x36F2B78 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
