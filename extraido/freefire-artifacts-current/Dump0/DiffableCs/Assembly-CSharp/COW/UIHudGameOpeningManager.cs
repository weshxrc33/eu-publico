// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGameOpeningManager : UIBaseController // TypeDefIndex: 21410
{

	// Fields
	public UISprite topBg; // 0xB0
	public UISprite bottomBg; // 0xB8
	public UILabel mapTxt; // 0xC0
	public UILabel dateTxt; // 0xC8
	public UILabel matchText; // 0xD0
	public UISprite tweenTopBg; // 0xD8
	private TweenPosition TopTween; // 0xE0
	public UISprite tweenBottomBg; // 0xE8
	private TweenPosition bottomTween; // 0xF0
	public Transform uiRoot; // 0xF8
	public GameObject animSprite; // 0x100
	public GameObject startEffect; // 0x108
	public GameObject endEffect; // 0x110
	public GameObject rankingText; // 0x118
	private UILabel[] m_Labels; // 0x120
	private TypewriterEffect[] m_Writers; // 0x128
	private int m_WriterIndex; // 0x130
	private uint m_DelayCallId; // 0x134
	private uint m_DelayShowAirlineTipsId; // 0x138
	private bool m_OpeningEnded; // 0x13C
	private bool m_HasRequestedOpeningActivityTips; // 0x13D
	private AudioResource m_TypeWriterSound; // 0x140
	private UINotificationQueueScheduler m_AirlineTipsScheduler; // 0x148
	private uint m_AirlineTipsTaskID; // 0x150
	private UIHUDEighthOnBoardTipsController m_EighthOnBoardTipsController; // 0x158
	private uint m_DelayShowDiwali25GPGameOpeningTipID; // 0x160
	private UIHudSA_GPOnBoardFlagInfoController m_SA_GPOnBoardFlagInfoController; // 0x168

	// Methods

	// RVA: 0x356B6C0 Offset: 0x356B6C0 VA: 0x356B6C0 Slot: 14
	protected override void Awake() { }

	// RVA: 0x356BBD0 Offset: 0x356BBD0 VA: 0x356BBD0
	private void Start() { }

	// RVA: 0x356C654 Offset: 0x356C654 VA: 0x356C654 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x356BDEC Offset: 0x356BDEC VA: 0x356BDEC
	private void SetUIData() { }

	// RVA: 0x356C900 Offset: 0x356C900 VA: 0x356C900
	private void EnableTypeWriter() { }

	[IteratorStateMachine]
	// RVA: 0x356CA64 Offset: 0x356CA64 VA: 0x356CA64
	private IEnumerator ShowAnimSprite() { }

	// RVA: 0x356CB40 Offset: 0x356CB40 VA: 0x356CB40
	private void ShowTween() { }

	// RVA: 0x356CE88 Offset: 0x356CE88 VA: 0x356CE88
	public void OnTypeWriterEffectFinished() { }

	// RVA: 0x356CFA8 Offset: 0x356CFA8 VA: 0x356CFA8
	private void resizeParticleShapeSize(GameObject effectGo) { }

	// RVA: 0x356D110 Offset: 0x356D110 VA: 0x356D110
	private void OnTweenFinish() { }

	// RVA: 0x356D16C Offset: 0x356D16C VA: 0x356D16C
	private void ShowOpeningNotifications() { }

	// RVA: 0x356D1E8 Offset: 0x356D1E8 VA: 0x356D1E8
	private void ShowOpeningActivityTips() { }

	// RVA: 0x356D2A8 Offset: 0x356D2A8 VA: 0x356D2A8
	private void ShowAirlineCurveTips() { }

	// RVA: 0x356C848 Offset: 0x356C848 VA: 0x356C848
	private void RemoveAirlineCurveTips() { }

	// RVA: 0x356D52C Offset: 0x356D52C VA: 0x356D52C
	private void ShowSA_GPOnBoardFlagInfo() { }

	// RVA: 0x356D990 Offset: 0x356D990 VA: 0x356D990
	private void ShowEighthOnBoardTips() { }

	// RVA: 0x356DCB4 Offset: 0x356DCB4 VA: 0x356DCB4
	private void ShowSFRoleplayOnBoard() { }

	// RVA: 0x356DF18 Offset: 0x356DF18 VA: 0x356DF18
	private void ShowWL25GPOnBoardTips() { }

	// RVA: 0x356E0B0 Offset: 0x356E0B0 VA: 0x356E0B0
	private void ShowTreasureHuntOnBoardTips() { }

	// RVA: 0x356EF78 Offset: 0x356EF78 VA: 0x356EF78
	private void ShowWL26_GPOnBoardTips() { }

	// RVA: 0x356E2C0 Offset: 0x356E2C0 VA: 0x356E2C0
	private void ShowCarni25GPOnBoardTips() { }

	// RVA: 0x356E5B4 Offset: 0x356E5B4 VA: 0x356E5B4
	private void ShowBlueTearsGPOnBoardTips() { }

	// RVA: 0x356E79C Offset: 0x356E79C VA: 0x356E79C
	private void ShowGB_GPOnBoardTips() { }

	// RVA: 0x356EC90 Offset: 0x356EC90 VA: 0x356EC90
	private void ShowJS_GPOnBoardTips() { }

	// RVA: 0x356EE70 Offset: 0x356EE70 VA: 0x356EE70
	private void ShowNIP26_GPOnBoardTips() { }

	// RVA: 0x356E97C Offset: 0x356E97C VA: 0x356E97C
	private void ShowBloodmoonGPOnBoardTips() { }

	// RVA: 0x356EB30 Offset: 0x356EB30 VA: 0x356EB30
	private void ShowNinthGPOnBoardTips() { }

	// RVA: 0x356F160 Offset: 0x356F160 VA: 0x356F160
	private void OnOpeningEnd() { }

	// RVA: 0x356F310 Offset: 0x356F310 VA: 0x356F310
	public void .ctor() { }

	// RVA: 0x356F3B0 Offset: 0x356F3B0 VA: 0x356F3B0
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x356F3B8 Offset: 0x356F3B8 VA: 0x356F3B8
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowAnimSprite>d__32 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 21409
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudGameOpeningManager <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x356CB14 Offset: 0x356CB14 VA: 0x356CB14
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x356F3C0 Offset: 0x356F3C0 VA: 0x356F3C0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x356F3C4 Offset: 0x356F3C4 VA: 0x356F3C4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x356F4A8 Offset: 0x356F4A8 VA: 0x356F4A8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x356F4B0 Offset: 0x356F4B0 VA: 0x356F4B0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x356F4F0 Offset: 0x356F4F0 VA: 0x356F4F0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
