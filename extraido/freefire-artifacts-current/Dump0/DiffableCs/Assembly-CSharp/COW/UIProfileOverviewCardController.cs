// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileOverviewCardController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 23129
{

	// Fields
	private const float RANK_ICON_SCALE = 0.7;
	private const string LOC_AVG_RATING_TIPS = "T_56_ZZ_PROFILE_AVGRATING_TIPS_DESC";
	private static readonly Vector3 LINE_POSITION_WITH_MEDAL; // 0x0
	private static readonly Vector3 LINE_POSITION_WITHOUT_MEDAL; // 0xC
	private static readonly Vector3 GRID_POSITION_WITH_MEDAL; // 0x18
	private static readonly Vector3 GRID_POSITION_WITHOUT_MEDAL; // 0x24
	private UIProfileOverviewCardView m_View; // 0xB0
	private UISprite m_ArrowSprite; // 0xB8
	private UIBRRankIconController m_BRRankIconCtrl; // 0xC0
	private UICSRankIconController m_CSRankIconCtrl; // 0xC8
	private int m_CardIndex; // 0xD0
	private bool m_IsArrowOpen; // 0xD4
	public Action<int> onExtendClick; // 0xD8

	// Methods

	// RVA: 0x3E2C1D0 Offset: 0x3E2C1D0 VA: 0x3E2C1D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E2C284 Offset: 0x3E2C284 VA: 0x3E2C284 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E2C614 Offset: 0x3E2C614 VA: 0x3E2C614 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E2C688 Offset: 0x3E2C688 VA: 0x3E2C688
	public void SetViewData(ProfileOverviewCardData data) { }

	// RVA: 0x3E2C7B4 Offset: 0x3E2C7B4 VA: 0x3E2C7B4
	private void RefreshBRData(ulong accountId, bool isCurrentSeason, uint seasonId) { }

	// RVA: 0x3E2CE20 Offset: 0x3E2CE20 VA: 0x3E2CE20
	private void RefreshCSData(ulong accountId, bool isCurrentSeason, uint seasonId) { }

	// RVA: 0x3E2D6F4 Offset: 0x3E2D6F4 VA: 0x3E2D6F4
	private void RefreshMedalRow(uint goldCnt, uint silverCnt, bool hasRatingSystem) { }

	// RVA: 0x3E2D984 Offset: 0x3E2D984 VA: 0x3E2D984
	private void RefreshBRKeyStats(ulong accountId, bool isCurrentSeason, uint kills, uint headShotKills, uint wins, uint gamesPlayed, uint top10PercentTimes, float kd) { }

	// RVA: 0x3E2DF0C Offset: 0x3E2DF0C VA: 0x3E2DF0C
	private void RefreshCSKeyStats(ulong accountId, bool isCurrentSeason, uint kills, uint headShotKills, uint assists, uint deaths, uint damage, uint gamesPlayed) { }

	// RVA: 0x3E2E728 Offset: 0x3E2E728 VA: 0x3E2E728
	private void OnExtendBtnClick() { }

	// RVA: 0x3E2D4A0 Offset: 0x3E2D4A0 VA: 0x3E2D4A0
	public void RefreshBtnArrow() { }

	// RVA: 0x3E2E7B8 Offset: 0x3E2E7B8 VA: 0x3E2E7B8
	public void SetExtendBtnState(bool show) { }

	// RVA: 0x3E2E87C Offset: 0x3E2E87C VA: 0x3E2E87C
	private void OnAvgRateTipClick() { }

	// RVA: 0x3E2E9B4 Offset: 0x3E2E9B4 VA: 0x3E2E9B4
	public void PlayAnim(float fromPosX) { }

	// RVA: 0x3E2D674 Offset: 0x3E2D674 VA: 0x3E2D674
	private static bool HasRatingSystem(double ratingPoints, uint ratingEnabledGames) { }

	// RVA: 0x3E2E69C Offset: 0x3E2E69C VA: 0x3E2E69C
	private static float CalcKDA(uint kills, uint assists, uint deaths) { }

	// RVA: 0x3E2E5A0 Offset: 0x3E2E5A0 VA: 0x3E2E5A0
	private static string FormatPercent(uint numerator, uint denominator) { }

	// RVA: 0x3E2D57C Offset: 0x3E2D57C VA: 0x3E2D57C
	private static string FormatSeasonPeriod(double openTime, double endTime) { }

	// RVA: 0x3E2EA88 Offset: 0x3E2EA88 VA: 0x3E2EA88 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3E2EB3C Offset: 0x3E2EB3C VA: 0x3E2EB3C Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3E2EC34 Offset: 0x3E2EC34 VA: 0x3E2EC34 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3E2ECCC Offset: 0x3E2ECCC VA: 0x3E2ECCC
	public void .ctor() { }

	// RVA: 0x3E2ED54 Offset: 0x3E2ED54 VA: 0x3E2ED54
	private static void .cctor() { }

	// RVA: 0x3E2EDBC Offset: 0x3E2EDBC VA: 0x3E2EDBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E2EDC4 Offset: 0x3E2EDC4 VA: 0x3E2EDC4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
