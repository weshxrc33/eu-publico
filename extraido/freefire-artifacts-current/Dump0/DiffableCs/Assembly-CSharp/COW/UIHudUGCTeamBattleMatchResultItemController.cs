// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUGCTeamBattleMatchResultItemController : UIHudMatchResultItemBaseController // TypeDefIndex: 17929
{

	// Fields
	protected UIHudUGCTeamBattleMatchResultItemView m_View; // 0x2A0
	private Color Bar2Color; // 0x2A8
	private Color Bar3Color; // 0x2B8
	private Color BarlColor; // 0x2C8
	private uint m_SreakScrollCallId; // 0x2D8
	private int m_scrollIndex; // 0x2DC
	private int BadgeMaskCount; // 0x2E0
	private int BadgeMaxCount; // 0x2E4
	private TeammateStats m_Player; // 0x2E8

	// Methods

	// RVA: 0x24F2484 Offset: 0x24F2484 VA: 0x24F2484
	public static ResourceID GetResourceID() { }

	// RVA: 0x24F2530 Offset: 0x24F2530 VA: 0x24F2530
	public void HandleGradeAndStreakPos(bool isConfigShowStreak = true) { }

	// RVA: 0x24F28B4 Offset: 0x24F28B4 VA: 0x24F28B4
	public void SetLocalTeam(bool localTeam) { }

	// RVA: 0x24F2974 Offset: 0x24F2974 VA: 0x24F2974
	public void InitGradePanelDepth(int depth) { }

	// RVA: 0x24F29F8 Offset: 0x24F29F8 VA: 0x24F29F8
	private void StreakScroll() { }

	// RVA: 0x24F2AC8 Offset: 0x24F2AC8 VA: 0x24F2AC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24F31B8 Offset: 0x24F31B8 VA: 0x24F31B8 Slot: 78
	protected override void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x24F3EDC Offset: 0x24F3EDC VA: 0x24F3EDC Slot: 85
	protected override void OnClickVisitorBtn() { }

	// RVA: 0x24F3688 Offset: 0x24F3688 VA: 0x24F3688
	private void UpdateBadgeInfo(TeammateStats data) { }

	// RVA: 0x24F3FF8 Offset: 0x24F3FF8 VA: 0x24F3FF8 Slot: 81
	public override void OnChangePageType(EMatchResultPageType pageType) { }

	// RVA: 0x24F41A4 Offset: 0x24F41A4 VA: 0x24F41A4 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x24F32D8 Offset: 0x24F32D8 VA: 0x24F32D8
	private void UpdatePlayerData(TeammateStats player) { }

	// RVA: 0x24F450C Offset: 0x24F450C VA: 0x24F450C
	private void UpdateTeamIndex(int index) { }

	// RVA: 0x24F426C Offset: 0x24F426C VA: 0x24F426C
	private void UpdateWinStreakIcon(uint playerStreakWins) { }

	// RVA: 0x24F4620 Offset: 0x24F4620 VA: 0x24F4620
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x24F47A0 Offset: 0x24F47A0 VA: 0x24F47A0
	public void ShowSelfBadgeVFX() { }

	[IteratorStateMachine]
	// RVA: 0x24F484C Offset: 0x24F484C VA: 0x24F484C
	private IEnumerator ShowSelfBadgeVFXCoroutine() { }

	// RVA: 0x24F4928 Offset: 0x24F4928 VA: 0x24F4928
	public void .ctor() { }

	// RVA: 0x24F4954 Offset: 0x24F4954 VA: 0x24F4954
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24F495C Offset: 0x24F495C VA: 0x24F495C
	public void <>iFixBaseProxy_OnSetPlayerData(TeammateStats P0, bool P1) { }

	// RVA: 0x24F4964 Offset: 0x24F4964 VA: 0x24F4964
	public void <>iFixBaseProxy_OnClickVisitorBtn() { }

	// RVA: 0x24F496C Offset: 0x24F496C VA: 0x24F496C
	public void <>iFixBaseProxy_OnChangePageType(EMatchResultPageType P0) { }

	// RVA: 0x24F4974 Offset: 0x24F4974 VA: 0x24F4974
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSelfBadgeVFXCoroutine>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17928
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUGCTeamBattleMatchResultItemController <>4__this; // 0x20
	private float <delay>5__2; // 0x28
	private int <i>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24F48FC Offset: 0x24F48FC VA: 0x24F48FC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24F497C Offset: 0x24F497C VA: 0x24F497C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24F4980 Offset: 0x24F4980 VA: 0x24F4980 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24F4AC4 Offset: 0x24F4AC4 VA: 0x24F4AC4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24F4ACC Offset: 0x24F4ACC VA: 0x24F4ACC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24F4B0C Offset: 0x24F4B0C VA: 0x24F4B0C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
