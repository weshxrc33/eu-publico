// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBattleStylePlayerStatsController : UIHudLevelPlayerStatsController // TypeDefIndex: 15996
{

	// Fields
	private const float m_CircleExpBarOffsetDegrees = 36;
	private const float m_CircleExpBarFillAmountMin = 0.1;
	private const float m_CircleExpBarFillAmountMax = 0.9;
	private const float m_LevelUpVfxLifetime = 5;
	private UIHudBattleStylePlayerStatsView m_View; // 0xB0
	private UIClickMask m_PopupClickMask; // 0xB8
	private VisualInstanceHolder m_LevelUpVfxHolder; // 0xC0
	private UIHudBattleStyleDetailTipsPopupWndController m_DetailTipPopoverCtrl; // 0xC8
	private UIModelLoadout m_ModelLoadout; // 0xD0
	private MOFLNNOHBOF m_BindPlayerModule; // 0xD8
	private Coroutine m_CreateClickMaskCoroutine; // 0xE0
	private float m_NextLvlShowPro; // 0xE8
	private bool m_NextLvlShowFlag; // 0xEC
	private Coroutine m_ShowNextCoroutine; // 0xF0
	private Coroutine m_ShowRewardCoroutine; // 0xF8
	private bool m_PlayingMaxAni; // 0x100

	// Methods

	// RVA: 0x1BA3AAC Offset: 0x1BA3AAC VA: 0x1BA3AAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BA3B50 Offset: 0x1BA3B50 VA: 0x1BA3B50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BA40A4 Offset: 0x1BA40A4 VA: 0x1BA40A4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1BA4470 Offset: 0x1BA4470 VA: 0x1BA4470 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1BA45B8 Offset: 0x1BA45B8 VA: 0x1BA45B8
	private void OnPlayerExpChange(uint playerID) { }

	// RVA: 0x1BA4960 Offset: 0x1BA4960 VA: 0x1BA4960
	private void OnPlayerLevelChange(uint playerID) { }

	// RVA: 0x1BA3DC8 Offset: 0x1BA3DC8 VA: 0x1BA3DC8
	private void SetupDefaultState() { }

	// RVA: 0x1BA51E4 Offset: 0x1BA51E4 VA: 0x1BA51E4
	private void RefreshBuildIcon() { }

	// RVA: 0x1BA4B9C Offset: 0x1BA4B9C VA: 0x1BA4B9C
	private void RefreshLevelProperties() { }

	// RVA: 0x1BA4764 Offset: 0x1BA4764 VA: 0x1BA4764
	private void RefreshExpProgress() { }

	// RVA: 0x1BA5508 Offset: 0x1BA5508 VA: 0x1BA5508
	private void ShowNextLevelInfo() { }

	[IteratorStateMachine]
	// RVA: 0x1BA5818 Offset: 0x1BA5818 VA: 0x1BA5818
	private IEnumerator DelayHideNextInfo() { }

	// RVA: 0x1BA52FC Offset: 0x1BA52FC VA: 0x1BA52FC
	private void ResetAnimation() { }

	// RVA: 0x1BA58EC Offset: 0x1BA58EC VA: 0x1BA58EC
	private void StopNextInfoCor() { }

	// RVA: 0x1BA5790 Offset: 0x1BA5790 VA: 0x1BA5790
	private void StopRewardCor() { }

	// RVA: 0x1BA4D2C Offset: 0x1BA4D2C VA: 0x1BA4D2C
	private void PlayLevelUpVfx() { }

	// RVA: 0x1BA5A18 Offset: 0x1BA5A18 VA: 0x1BA5A18
	private void SetNextBuildIcon(byte nextLevel) { }

	// RVA: 0x1BA5B2C Offset: 0x1BA5B2C VA: 0x1BA5B2C
	private void RefreshLevelMaxVfx() { }

	[IteratorStateMachine]
	// RVA: 0x1BA5970 Offset: 0x1BA5970 VA: 0x1BA5970
	private IEnumerator DelayHideContine() { }

	// RVA: 0x1BA4214 Offset: 0x1BA4214 VA: 0x1BA4214
	private void ReleaseAllVfxInstances() { }

	// RVA: 0x1BA4314 Offset: 0x1BA4314 VA: 0x1BA4314
	private void TryDestroyClickMask() { }

	// RVA: 0x1BA4390 Offset: 0x1BA4390 VA: 0x1BA4390
	private void TryCloseDetailTipPopover() { }

	// RVA: 0x1BA4290 Offset: 0x1BA4290 VA: 0x1BA4290
	private void TryStopCreateClickMaskCoroutine() { }

	// RVA: 0x1BA5C78 Offset: 0x1BA5C78 VA: 0x1BA5C78
	private void StartCreateClickMaskCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x1BA5D48 Offset: 0x1BA5D48 VA: 0x1BA5D48
	private IEnumerator CreateClickMask() { }

	// RVA: 0x1BA5E1C Offset: 0x1BA5E1C VA: 0x1BA5E1C
	private void OnClickMaskTriggered() { }

	// RVA: 0x1BA5E7C Offset: 0x1BA5E7C VA: 0x1BA5E7C
	private void ShowDetailTipPopoverWithClickMask(bool withGuideTargetWidget) { }

	// RVA: 0x1BA3FD0 Offset: 0x1BA3FD0 VA: 0x1BA3FD0
	private void AddEventDelegates() { }

	// RVA: 0x1BA6290 Offset: 0x1BA6290 VA: 0x1BA6290
	private void OnPopoverPressBtnPress(GameObject go) { }

	// RVA: 0x1BA63C0 Offset: 0x1BA63C0 VA: 0x1BA63C0 Slot: 56
	public override void RefreshContent() { }

	// RVA: 0x1BA6430 Offset: 0x1BA6430 VA: 0x1BA6430 Slot: 57
	public override void BindPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x1BA66CC Offset: 0x1BA66CC VA: 0x1BA66CC
	public void .ctor() { }

	// RVA: 0x1BA66E0 Offset: 0x1BA66E0 VA: 0x1BA66E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BA66E8 Offset: 0x1BA66E8 VA: 0x1BA66E8
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1BA66F0 Offset: 0x1BA66F0 VA: 0x1BA66F0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1BA66F8 Offset: 0x1BA66F8 VA: 0x1BA66F8
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x1BA6700 Offset: 0x1BA6700 VA: 0x1BA6700
	public void <>iFixBaseProxy_BindPlayer(HMGPJFPFGNN P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateClickMask>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15993
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBattleStylePlayerStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BA5DF0 Offset: 0x1BA5DF0 VA: 0x1BA5DF0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BA6734 Offset: 0x1BA6734 VA: 0x1BA6734 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BA6738 Offset: 0x1BA6738 VA: 0x1BA6738 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BA6A08 Offset: 0x1BA6A08 VA: 0x1BA6A08 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BA6A10 Offset: 0x1BA6A10 VA: 0x1BA6A10 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BA6A50 Offset: 0x1BA6A50 VA: 0x1BA6A50 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHideContine>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15994
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBattleStylePlayerStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BA5C4C Offset: 0x1BA5C4C VA: 0x1BA5C4C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BA6A58 Offset: 0x1BA6A58 VA: 0x1BA6A58 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BA6A5C Offset: 0x1BA6A5C VA: 0x1BA6A5C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BA6B48 Offset: 0x1BA6B48 VA: 0x1BA6B48 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BA6B50 Offset: 0x1BA6B50 VA: 0x1BA6B50 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BA6B90 Offset: 0x1BA6B90 VA: 0x1BA6B90 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayHideNextInfo>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15995
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBattleStylePlayerStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1BA58C0 Offset: 0x1BA58C0 VA: 0x1BA58C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1BA6B98 Offset: 0x1BA6B98 VA: 0x1BA6B98 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1BA6B9C Offset: 0x1BA6B9C VA: 0x1BA6B9C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1BA6C68 Offset: 0x1BA6C68 VA: 0x1BA6C68 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1BA6C70 Offset: 0x1BA6C70 VA: 0x1BA6C70 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1BA6CB0 Offset: 0x1BA6CB0 VA: 0x1BA6CB0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
