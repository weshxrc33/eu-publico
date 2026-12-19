// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudNormalMatchResultItemController : UIHudMatchResultItemBaseController // TypeDefIndex: 17898
{

	// Fields
	protected UIHudNormalMatchResultItemView m_View; // 0x2A0
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x2A8
	private GameObject m_PrimeAvatarFrame; // 0x2B0
	private ResourceID m_AvatarFrameRes; // 0x2B8
	private float m_RatingNum; // 0x2BC
	private Color BarlColor; // 0x2C0
	private Color Bar2Color; // 0x2D0
	private Color Bar3Color; // 0x2E0
	private Color Bar4Color; // 0x2F0
	private Color Bar5Color; // 0x300
	private uint m_SreakScrollCallId; // 0x310
	private int m_scrollIndex; // 0x314
	private TeammateStats m_Player; // 0x318
	private MatchStats m_MatchStats; // 0x320
	private List<UIStandardItemMiniController> m_AdminAbuseRewards; // 0x328
	private int SelfBadgeMaxCount; // 0x330
	private int NotSelfBadgeMaxCount; // 0x334
	private int BadgeMaskCountSelf; // 0x338
	private int BadgeMaskCountNotSelf; // 0x33C

	// Methods

	// RVA: 0x24C6664 Offset: 0x24C6664 VA: 0x24C6664
	private bool RefreshAdminAbuseResult(TeammateStats player) { }

	// RVA: 0x24C6CE0 Offset: 0x24C6CE0 VA: 0x24C6CE0
	public static ResourceID GetResourceID() { }

	// RVA: 0x24C6D8C Offset: 0x24C6D8C VA: 0x24C6D8C
	public void SetLocalTeam(bool localTeam) { }

	// RVA: 0x24C6E4C Offset: 0x24C6E4C VA: 0x24C6E4C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24C75B0 Offset: 0x24C75B0 VA: 0x24C75B0 Slot: 78
	protected override void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x24C80B8 Offset: 0x24C80B8 VA: 0x24C80B8 Slot: 79
	public override void OnSetMatchData(MatchStats stats) { }

	// RVA: 0x24C8160 Offset: 0x24C8160 VA: 0x24C8160 Slot: 85
	protected override void OnClickVisitorBtn() { }

	// RVA: 0x24C827C Offset: 0x24C827C VA: 0x24C827C
	public void InitGradePanelDepth(int depth) { }

	// RVA: 0x24C83F8 Offset: 0x24C83F8 VA: 0x24C83F8 Slot: 81
	public override void OnChangePageType(EMatchResultPageType pageType) { }

	// RVA: 0x24C86E8 Offset: 0x24C86E8 VA: 0x24C86E8
	public void ShowRatingUIFX() { }

	// RVA: 0x24C88D0 Offset: 0x24C88D0 VA: 0x24C88D0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x24C7730 Offset: 0x24C7730 VA: 0x24C7730
	private void UpdatePlayerData(TeammateStats player) { }

	// RVA: 0x24C8E3C Offset: 0x24C8E3C VA: 0x24C8E3C Slot: 77
	public override void SetGradeInfo(bool isMVP, bool win, string gradeTxt = "", bool hideScroe = false, bool isToxic = false) { }

	// RVA: 0x24C8F24 Offset: 0x24C8F24 VA: 0x24C8F24
	private void UpdateWinStreakIconAndRating(uint playerStreakWins, float br_ranking_rating_point, bool isMvp) { }

	// RVA: 0x24C944C Offset: 0x24C944C VA: 0x24C944C
	private void UpdateWinStreakIconLabel(GameObject steakContainer, UILabel streakTxt, UISprite icon, uint playerStreakWins) { }

	// RVA: 0x24C8D28 Offset: 0x24C8D28 VA: 0x24C8D28
	private void UpdateTeamIndex(int index) { }

	// RVA: 0x24C96BC Offset: 0x24C96BC VA: 0x24C96BC
	public void HandleGradeAndStreakPos() { }

	// RVA: 0x24C9ABC Offset: 0x24C9ABC VA: 0x24C9ABC
	private void StreakScroll() { }

	// RVA: 0x24C9B6C Offset: 0x24C9B6C VA: 0x24C9B6C
	private void OnPlatformHeadpicGetted() { }

	// RVA: 0x24C9CEC Offset: 0x24C9CEC VA: 0x24C9CEC Slot: 96
	protected virtual void UpdateBadgeInfo(TeammateStats data) { }

	// RVA: 0x24CA524 Offset: 0x24CA524 VA: 0x24CA524
	public void SetInfoTxTPos(float[] posX) { }

	// RVA: 0x24CA7A8 Offset: 0x24CA7A8 VA: 0x24CA7A8
	public void SetDataTxTPos(float[] posX) { }

	// RVA: 0x24CAAFC Offset: 0x24CAAFC VA: 0x24CAAFC
	public void ShowSelfBadgeVFX() { }

	[IteratorStateMachine]
	// RVA: 0x24CABA8 Offset: 0x24CABA8 VA: 0x24CABA8
	private IEnumerator ShowSelfBadgeVFXCoroutine() { }

	// RVA: 0x24C8998 Offset: 0x24C8998 VA: 0x24C8998
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x24CAC84 Offset: 0x24CAC84 VA: 0x24CAC84
	public void .ctor() { }

	// RVA: 0x24CACC0 Offset: 0x24CACC0 VA: 0x24CACC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24CACC8 Offset: 0x24CACC8 VA: 0x24CACC8
	public void <>iFixBaseProxy_OnSetPlayerData(TeammateStats P0, bool P1) { }

	// RVA: 0x24CACD0 Offset: 0x24CACD0 VA: 0x24CACD0
	public void <>iFixBaseProxy_OnSetMatchData(MatchStats P0) { }

	// RVA: 0x24CACD8 Offset: 0x24CACD8 VA: 0x24CACD8
	public void <>iFixBaseProxy_OnClickVisitorBtn() { }

	// RVA: 0x24CACE0 Offset: 0x24CACE0 VA: 0x24CACE0
	public void <>iFixBaseProxy_OnChangePageType(EMatchResultPageType P0) { }

	// RVA: 0x24CACE8 Offset: 0x24CACE8 VA: 0x24CACE8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x24CACF0 Offset: 0x24CACF0 VA: 0x24CACF0
	public void <>iFixBaseProxy_SetGradeInfo(bool P0, bool P1, string P2, bool P3, bool P4) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowSelfBadgeVFXCoroutine>d__42 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17897
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudNormalMatchResultItemController <>4__this; // 0x20
	private float <delay>5__2; // 0x28
	private int <i>5__3; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x24CAC58 Offset: 0x24CAC58 VA: 0x24CAC58
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x24CACF8 Offset: 0x24CACF8 VA: 0x24CACF8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x24CACFC Offset: 0x24CACFC VA: 0x24CACFC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x24CAE40 Offset: 0x24CAE40 VA: 0x24CAE40 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x24CAE48 Offset: 0x24CAE48 VA: 0x24CAE48 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x24CAE88 Offset: 0x24CAE88 VA: 0x24CAE88 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
