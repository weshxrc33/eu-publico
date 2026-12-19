// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudBattleLevelPlayerStatsController : UIHudLevelPlayerStatsController // TypeDefIndex: 16238
{

	// Fields
	private static readonly WaitForSeconds m_DetailTipsAfterShopWaitSecs; // 0x0
	private const string m_LevelUpAnimationClipName1 = "UIFX_UIHudBattleLevelPlayerStats";
	private const string m_LevelUpAnimationClipName2 = "UIFX_UIHudBattleLevelPlayerStats_2";
	private const float m_LevelUpAnimationClipDuration1 = 3.5;
	private const float m_LevelUpAnimationClipDuration2 = 0.7;
	private const float m_CircleExpBarOffsetDegrees = 36;
	private const float m_CircleExpBarFillAmountMin = 0.1;
	private const float m_CircleExpBarFillAmountMax = 0.9;
	private const float m_ExpIncreaseVfxLifetime = 5;
	private const float m_LevelUpVfxLifetime = 5;
	private const float m_DetailTipsAfterShopDurationSecs = 3;
	private byte m_PreviousPlayerLevelOnDetailTipShown; // 0xAA
	private UIHudBattleLevelPlayerStatsView m_View; // 0xB0
	private UIClickMask m_PopupClickMask; // 0xB8
	private VisualInstanceHolder m_ExpIncreaseVfxHolder; // 0xC0
	private VisualInstanceHolder m_LevelUpVfxHolder; // 0xC8
	private VisualInstanceHolder m_LevelMaxVfxHolder; // 0xD0
	private UIHudBattleLevelDetailTipsPopupWndController m_DetailTipPopoverCtrl; // 0xD8
	private BJEJIPHIAKJ m_BattleLevelModule; // 0xE0
	private AHFMKMNHNCC m_BindPlayerModule; // 0xE8
	private Coroutine m_LevelUpAnimationCoroutine; // 0xF0
	private Coroutine m_CreateClickMaskCoroutine; // 0xF8

	// Methods

	// RVA: 0x1C93AD0 Offset: 0x1C93AD0 VA: 0x1C93AD0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C93B74 Offset: 0x1C93B74 VA: 0x1C93B74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C942E4 Offset: 0x1C942E4 VA: 0x1C942E4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C947C4 Offset: 0x1C947C4 VA: 0x1C947C4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x1C94914 Offset: 0x1C94914 VA: 0x1C94914
	private void OnPlayerExpChange(uint playerID) { }

	// RVA: 0x1C94D3C Offset: 0x1C94D3C VA: 0x1C94D3C
	private void OnPlayerLevelChange(uint playerID) { }

	// RVA: 0x1C95A18 Offset: 0x1C95A18 VA: 0x1C95A18
	private void OnCSShopHideTryShowDetailTipPopover() { }

	// RVA: 0x1C93EC0 Offset: 0x1C93EC0 VA: 0x1C93EC0
	private void SetupDefaultState() { }

	// RVA: 0x1C95EA8 Offset: 0x1C95EA8 VA: 0x1C95EA8
	private void RefreshBuildIcon() { }

	// RVA: 0x1C94F00 Offset: 0x1C94F00 VA: 0x1C94F00
	private void RefreshLevelProperties() { }

	// RVA: 0x1C94AC8 Offset: 0x1C94AC8 VA: 0x1C94AC8
	private void RefreshExpProgress() { }

	// RVA: 0x1C957FC Offset: 0x1C957FC VA: 0x1C957FC
	private void StartLevelUpAnimationFCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x1C96028 Offset: 0x1C96028 VA: 0x1C96028
	private IEnumerator LevelUpAnimationProcedure() { }

	// RVA: 0x1C95388 Offset: 0x1C95388 VA: 0x1C95388
	private void PlayLevelUpVfx() { }

	// RVA: 0x1C94BEC Offset: 0x1C94BEC VA: 0x1C94BEC
	private void PlayExpIncreaseVfx() { }

	// RVA: 0x1C954D8 Offset: 0x1C954D8 VA: 0x1C954D8
	private void RefreshLevelMaxVfx() { }

	// RVA: 0x1C94410 Offset: 0x1C94410 VA: 0x1C94410
	private void ReleaseAllVfxInstances() { }

	// RVA: 0x1C94668 Offset: 0x1C94668 VA: 0x1C94668
	private void TryDestroyClickMask() { }

	// RVA: 0x1C946E4 Offset: 0x1C946E4 VA: 0x1C946E4
	private void TryCloseDetailTipPopover() { }

	// RVA: 0x1C944E4 Offset: 0x1C944E4 VA: 0x1C944E4
	private void TryStopCreateClickMaskCoroutine() { }

	// RVA: 0x1C95FA4 Offset: 0x1C95FA4 VA: 0x1C95FA4
	private void TryStopLevelUpAnimationCoroutine() { }

	// RVA: 0x1C94568 Offset: 0x1C94568 VA: 0x1C94568
	private void StopLevelUpAnimationCoroutineWithReset() { }

	// RVA: 0x1C960FC Offset: 0x1C960FC VA: 0x1C960FC
	private void StartCreateClickMaskCoroutine() { }

	[IteratorStateMachine]
	// RVA: 0x1C961CC Offset: 0x1C961CC VA: 0x1C961CC
	private IEnumerator CreateClickMask() { }

	// RVA: 0x1C962A0 Offset: 0x1C962A0 VA: 0x1C962A0
	private void OnClickMaskTriggered() { }

	// RVA: 0x1C95AE0 Offset: 0x1C95AE0 VA: 0x1C95AE0
	private void ShowDetailTipPopoverWithClickMask(bool withGuideTargetWidget) { }

	[IteratorStateMachine]
	// RVA: 0x1C95E00 Offset: 0x1C95E00 VA: 0x1C95E00
	private IEnumerator HideDetailTipAndClickMaskCoroutine() { }

	// RVA: 0x1C94210 Offset: 0x1C94210 VA: 0x1C94210
	private void AddEventDelegates() { }

	// RVA: 0x1C9632C Offset: 0x1C9632C VA: 0x1C9632C
	private void OnPopoverPressBtnPress(GameObject go, bool pressed) { }

	// RVA: 0x1C963B8 Offset: 0x1C963B8 VA: 0x1C963B8 Slot: 56
	public override void RefreshContent() { }

	// RVA: 0x1C96420 Offset: 0x1C96420 VA: 0x1C96420 Slot: 57
	public override void BindPlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x1C9659C Offset: 0x1C9659C VA: 0x1C9659C
	public void .ctor() { }

	// RVA: 0x1C965A4 Offset: 0x1C965A4 VA: 0x1C965A4
	private static void .cctor() { }

	// RVA: 0x1C96628 Offset: 0x1C96628 VA: 0x1C96628
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C96630 Offset: 0x1C96630 VA: 0x1C96630
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1C96638 Offset: 0x1C96638 VA: 0x1C96638
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x1C96640 Offset: 0x1C96640 VA: 0x1C96640
	public void <>iFixBaseProxy_RefreshContent() { }

	// RVA: 0x1C96648 Offset: 0x1C96648 VA: 0x1C96648
	public void <>iFixBaseProxy_BindPlayer(HMGPJFPFGNN P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateClickMask>d__45 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16235
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBattleLevelPlayerStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C96274 Offset: 0x1C96274 VA: 0x1C96274
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C9667C Offset: 0x1C9667C VA: 0x1C9667C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C96680 Offset: 0x1C96680 VA: 0x1C96680 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C9690C Offset: 0x1C9690C VA: 0x1C9690C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C96914 Offset: 0x1C96914 VA: 0x1C96914 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C96954 Offset: 0x1C96954 VA: 0x1C96954 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HideDetailTipAndClickMaskCoroutine>d__48 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16236
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBattleLevelPlayerStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C96300 Offset: 0x1C96300 VA: 0x1C96300
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C9695C Offset: 0x1C9695C VA: 0x1C9695C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C96960 Offset: 0x1C96960 VA: 0x1C96960 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C96ADC Offset: 0x1C96ADC VA: 0x1C96ADC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C96AE4 Offset: 0x1C96AE4 VA: 0x1C96AE4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C96B24 Offset: 0x1C96B24 VA: 0x1C96B24 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LevelUpAnimationProcedure>d__34 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16237
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudBattleLevelPlayerStatsController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C960D0 Offset: 0x1C960D0 VA: 0x1C960D0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C96B2C Offset: 0x1C96B2C VA: 0x1C96B2C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C96B30 Offset: 0x1C96B30 VA: 0x1C96B30 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C96D3C Offset: 0x1C96D3C VA: 0x1C96D3C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C96D44 Offset: 0x1C96D44 VA: 0x1C96D44 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C96D84 Offset: 0x1C96D84 VA: 0x1C96D84 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
