// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTeamBattleMatchResultItemController : UIHudMatchResultItemBaseController // TypeDefIndex: 17908
{

	// Fields
	protected UIHudTeamBattleMatchResultItemView m_View; // 0x2A0
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x2A8
	private GameObject m_PrimeAvatarFrame; // 0x2B0
	private ResourceID m_AvatarFrameRes; // 0x2B8
	private Color Bar2Color; // 0x2BC
	private Color Bar3Color; // 0x2CC
	private Color BarlColor; // 0x2DC
	private uint m_SreakScrollCallId; // 0x2EC
	private int m_scrollIndex; // 0x2F0
	private int BadgeMaskCount; // 0x2F4
	private int BadgeMaxCount; // 0x2F8
	private TeammateStats m_Player; // 0x300
	private bool isRankMode; // 0x308
	private bool m_IsCSRankRatingOpen; // 0x309
	private bool m_HideWinStreakIcon; // 0x30A
	private float m_RatingNum; // 0x30C

	// Methods

	// RVA: 0x24DBFBC Offset: 0x24DBFBC VA: 0x24DBFBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x24DC068 Offset: 0x24DC068 VA: 0x24DC068
	public void HandleGradeAndStreakPos(bool isConfigShowStreak = true) { }

	// RVA: 0x24DC458 Offset: 0x24DC458 VA: 0x24DC458
	public void SetCSRankRatingView(bool isMvp, bool isWin, bool isToxic, float ratingPoint, bool hideWinStreakIcon = false) { }

	// RVA: 0x24DCAD0 Offset: 0x24DCAD0 VA: 0x24DCAD0
	public void SetLocalTeam(bool localTeam) { }

	// RVA: 0x24DCB90 Offset: 0x24DCB90 VA: 0x24DCB90
	public void InitGradePanelDepth(int depth) { }

	// RVA: 0x24DCC14 Offset: 0x24DCC14 VA: 0x24DCC14
	private void StreakScroll() { }

	// RVA: 0x24DCCE4 Offset: 0x24DCCE4 VA: 0x24DCCE4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24DD47C Offset: 0x24DD47C VA: 0x24DD47C Slot: 78
	protected override void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x24DE740 Offset: 0x24DE740 VA: 0x24DE740 Slot: 85
	protected override void OnClickVisitorBtn() { }

	// RVA: 0x24DDEEC Offset: 0x24DDEEC VA: 0x24DDEEC
	private void UpdateBadgeInfo(TeammateStats data) { }

	// RVA: 0x24DE85C Offset: 0x24DE85C VA: 0x24DE85C Slot: 79
	public override void OnSetMatchData(MatchStats stats) { }

	// RVA: 0x24DE8EC Offset: 0x24DE8EC VA: 0x24DE8EC Slot: 81
	public override void OnChangePageType(EMatchResultPageType pageType) { }

	// RVA: 0x24DEA98 Offset: 0x24DEA98 VA: 0x24DEA98
	public void ShowRatingUIFX() { }

	// RVA: 0x24DEC80 Offset: 0x24DEC80 VA: 0x24DEC80 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x24DD5A0 Offset: 0x24DD5A0 VA: 0x24DD5A0
	private void UpdatePlayerData(TeammateStats player) { }

	// RVA: 0x24DF0D8 Offset: 0x24DF0D8 VA: 0x24DF0D8
	private void UpdateTeamIndex(int index) { }

	// RVA: 0x24DC790 Offset: 0x24DC790 VA: 0x24DC790
	private void UpdateWinStreakIcon(uint playerStreakWins) { }

	// RVA: 0x24DF1EC Offset: 0x24DF1EC VA: 0x24DF1EC
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x24DF36C Offset: 0x24DF36C VA: 0x24DF36C
	public void ShowSelfBadgeVFX() { }

	[IteratorStateMachine]
	// RVA: 0x24DF418 Offset: 0x24DF418 VA: 0x24DF418
	private IEnumerator ShowSelfBadgeVFXCoroutine() { }

	// RVA: 0x24DED48 Offset: 0x24DED48 VA: 0x24DED48
	protected void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x24DF4F4 Offset: 0x24DF4F4 VA: 0x24DF4F4
	public void .ctor() { }

	// RVA: 0x24DF520 Offset: 0x24DF520 VA: 0x24DF520
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24DF528 Offset: 0x24DF528 VA: 0x24DF528
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x24DF530 Offset: 0x24DF530 VA: 0x24DF530
	public void <>iFixBaseProxy_OnSetPlayerData(TeammateStats P0, bool P1) { }

	// RVA: 0x24DF538 Offset: 0x24DF538 VA: 0x24DF538
	public void <>iFixBaseProxy_OnClickVisitorBtn() { }

	// RVA: 0x24DF540 Offset: 0x24DF540 VA: 0x24DF540
	public void <>iFixBaseProxy_OnSetMatchData(MatchStats P0) { }

	// RVA: 0x24DF548 Offset: 0x24DF548 VA: 0x24DF548
	public void <>iFixBaseProxy_OnChangePageType(EMatchResultPageType P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSelfBadgeVFXCoroutine>d__35 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17907
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTeamBattleMatchResultItemController <>4__this; // 0x20
	private float <delay>5__2; // 0x28
	private int <i>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24DF4C8 Offset: 0x24DF4C8 VA: 0x24DF4C8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24DF550 Offset: 0x24DF550 VA: 0x24DF550 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24DF554 Offset: 0x24DF554 VA: 0x24DF554 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24DF698 Offset: 0x24DF698 VA: 0x24DF698 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24DF6A0 Offset: 0x24DF6A0 VA: 0x24DF6A0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24DF6E0 Offset: 0x24DF6E0 VA: 0x24DF6E0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
