// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITwentyFourSeasonYearMainController : UISeasonYearMainBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19022
{

	// Fields
	private UITwentyFourSeasonYearMainView m_View; // 0x100
	private const uint AllHeroicCnt = 12;
	private uint m_PopAnimDelayCall; // 0x108
	private uint m_MainAnimDelayCall; // 0x10C
	private uint m_MainSoundDelayCall; // 0x110
	private bool m_HasFinishMainAnim; // 0x114
	public uint HeroicCnt; // 0x118

	// Methods

	// RVA: 0x29DA528 Offset: 0x29DA528 VA: 0x29DA528
	public static ResourceID GetResourceID() { }

	// RVA: 0x29DA5D4 Offset: 0x29DA5D4 VA: 0x29DA5D4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x29DA8C8 Offset: 0x29DA8C8 VA: 0x29DA8C8 Slot: 67
	protected override uint GetSeasonYearId() { }

	// RVA: 0x29DA928 Offset: 0x29DA928 VA: 0x29DA928 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x29DAA70 Offset: 0x29DAA70 VA: 0x29DAA70 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x29DAB54 Offset: 0x29DAB54 VA: 0x29DAB54 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x29DAD44 Offset: 0x29DAD44 VA: 0x29DAD44 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x29DAEC4 Offset: 0x29DAEC4 VA: 0x29DAEC4 Slot: 58
	protected override void OnPlayStartAnim(UiSeasonyearPlaystartanimContext ctx) { }

	// RVA: 0x29DB0A8 Offset: 0x29DB0A8 VA: 0x29DB0A8
	private void SetCDN() { }

	// RVA: 0x29DA7DC Offset: 0x29DA7DC VA: 0x29DA7DC
	private void InitView() { }

	[IteratorStateMachine]
	// RVA: 0x29DB1D8 Offset: 0x29DB1D8 VA: 0x29DB1D8
	private IEnumerator DelayShowProgressAndRewardView() { }

	// RVA: 0x29DB28C Offset: 0x29DB28C VA: 0x29DB28C Slot: 60
	protected override void SetPointView() { }

	// RVA: 0x29DB43C Offset: 0x29DB43C VA: 0x29DB43C Slot: 61
	protected override void InitProgressDict() { }

	// RVA: 0x29DB6D4 Offset: 0x29DB6D4 VA: 0x29DB6D4 Slot: 62
	public override void PlayMainAnim(int animType) { }

	// RVA: 0x29DB960 Offset: 0x29DB960 VA: 0x29DB960 Slot: 63
	protected override void SetHeroicCntAndProgressView() { }

	// RVA: 0x29DC048 Offset: 0x29DC048 VA: 0x29DC048 Slot: 64
	protected override void SetBRHeroicPointsView() { }

	// RVA: 0x29DC2D0 Offset: 0x29DC2D0 VA: 0x29DC2D0 Slot: 65
	protected override void SetCSHeroicPointsView() { }

	// RVA: 0x29DC558 Offset: 0x29DC558 VA: 0x29DC558 Slot: 66
	protected override void SetRewardView() { }

	// RVA: 0x29DBEC0 Offset: 0x29DBEC0 VA: 0x29DBEC0
	private void SetThumbCurrentClaimView() { }

	// RVA: 0x29DC8BC Offset: 0x29DC8BC VA: 0x29DC8BC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x29DC8C0 Offset: 0x29DC8C0 VA: 0x29DC8C0
	private void <OnPlayStartAnim>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x29DC8F8 Offset: 0x29DC8F8 VA: 0x29DC8F8
	private void <PlayMainAnim>b__20_0() { }

	// RVA: 0x29DC9AC Offset: 0x29DC9AC VA: 0x29DC9AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29DC9B0 Offset: 0x29DC9B0 VA: 0x29DC9B0
	public uint <>iFixBaseProxy_GetSeasonYearId() { }

	// RVA: 0x29DCA18 Offset: 0x29DCA18 VA: 0x29DCA18
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x29DCA20 Offset: 0x29DCA20 VA: 0x29DCA20
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x29DCA24 Offset: 0x29DCA24 VA: 0x29DCA24
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x29DCA2C Offset: 0x29DCA2C VA: 0x29DCA2C
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x29DCA34 Offset: 0x29DCA34 VA: 0x29DCA34
	public void <>iFixBaseProxy_OnPlayStartAnim(UiSeasonyearPlaystartanimContext P0) { }

	// RVA: 0x29DCA98 Offset: 0x29DCA98 VA: 0x29DCA98
	public void <>iFixBaseProxy_SetPointView() { }

	// RVA: 0x29DCAF4 Offset: 0x29DCAF4 VA: 0x29DCAF4
	public void <>iFixBaseProxy_InitProgressDict() { }

	// RVA: 0x29DCB50 Offset: 0x29DCB50 VA: 0x29DCB50
	public void <>iFixBaseProxy_PlayMainAnim(int P0) { }

	// RVA: 0x29DCB54 Offset: 0x29DCB54 VA: 0x29DCB54
	public void <>iFixBaseProxy_SetHeroicCntAndProgressView() { }

	// RVA: 0x29DCBB0 Offset: 0x29DCBB0 VA: 0x29DCBB0
	public void <>iFixBaseProxy_SetBRHeroicPointsView() { }

	// RVA: 0x29DCC0C Offset: 0x29DCC0C VA: 0x29DCC0C
	public void <>iFixBaseProxy_SetCSHeroicPointsView() { }

	// RVA: 0x29DCC68 Offset: 0x29DCC68 VA: 0x29DCC68
	public void <>iFixBaseProxy_SetRewardView() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowProgressAndRewardView>d__17 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19021
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UITwentyFourSeasonYearMainController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x29F7068 Offset: 0x29F7068 VA: 0x29F7068
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x29F7094 Offset: 0x29F7094 VA: 0x29F7094 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x29F7098 Offset: 0x29F7098 VA: 0x29F7098 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x29F7148 Offset: 0x29F7148 VA: 0x29F7148 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x29F7150 Offset: 0x29F7150 VA: 0x29F7150 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x29F7190 Offset: 0x29F7190 VA: 0x29F7190 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
