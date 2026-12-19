// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTeamBattleMatchResultDataItemController : UIHudMatchResultItemBaseController // TypeDefIndex: 22114
{

	// Fields
	private UIHudTeamBattleMatchResultDataItemView m_View; // 0x2A0
	private TeammateStats m_Player; // 0x2A8
	private GameObject m_PrimeAvatarFrame; // 0x2B0
	private ResourceID m_AvatarFrameRes; // 0x2B8
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x2C0
	private uint m_SreakScrollCallId; // 0x2C8
	private int m_scrollIndex; // 0x2CC
	private bool m_IsCSRankRatingOpen; // 0x2D0
	private bool m_HideWinStreakIcon; // 0x2D1
	private float m_RatingNum; // 0x2D4

	// Methods

	// RVA: 0x3934410 Offset: 0x3934410 VA: 0x3934410
	public static ResourceID GetResourceID() { }

	// RVA: 0x39344BC Offset: 0x39344BC VA: 0x39344BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3934710 Offset: 0x3934710 VA: 0x3934710 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x39347D8 Offset: 0x39347D8 VA: 0x39347D8 Slot: 78
	protected override void OnSetPlayerData(TeammateStats data, bool single) { }

	// RVA: 0x393521C Offset: 0x393521C VA: 0x393521C
	public void HandleGradeAndStreakPos(bool isConfigShowStreak = true) { }

	// RVA: 0x39355A8 Offset: 0x39355A8 VA: 0x39355A8
	public void InitGradePanelDepth(int depth) { }

	// RVA: 0x393562C Offset: 0x393562C VA: 0x393562C
	private void StreakScroll() { }

	// RVA: 0x39348A8 Offset: 0x39348A8 VA: 0x39348A8
	private void UpdatePlayerData(TeammateStats player) { }

	// RVA: 0x3935A8C Offset: 0x3935A8C VA: 0x3935A8C
	private void UpdateWinStreakIcon(uint playerStreakWins) { }

	// RVA: 0x3935D30 Offset: 0x3935D30 VA: 0x3935D30
	public void SetCSRankRatingView(bool isMvp, bool isWin, bool isToxic, float ratingPoint, bool hideWinStreakIcon = false) { }

	// RVA: 0x3936094 Offset: 0x3936094 VA: 0x3936094 Slot: 81
	public override void OnChangePageType(EMatchResultPageType pageType) { }

	// RVA: 0x3936220 Offset: 0x3936220 VA: 0x3936220
	public void ShowRatingUIFX() { }

	// RVA: 0x39356FC Offset: 0x39356FC VA: 0x39356FC
	protected void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x3936404 Offset: 0x3936404 VA: 0x3936404
	public void .ctor() { }

	// RVA: 0x393640C Offset: 0x393640C VA: 0x393640C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3936414 Offset: 0x3936414 VA: 0x3936414
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x393641C Offset: 0x393641C VA: 0x393641C
	public void <>iFixBaseProxy_OnSetPlayerData(TeammateStats P0, bool P1) { }

	// RVA: 0x3936424 Offset: 0x3936424 VA: 0x3936424
	public void <>iFixBaseProxy_OnChangePageType(EMatchResultPageType P0) { }
}
