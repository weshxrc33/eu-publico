// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISeasonStatsDetailInfoItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 23451
{

	// Fields
	private UISeasonStatsDetailInfoItemView m_View; // 0xB0
	private float FormContanerBrRatingPosY; // 0xB8
	private int m_Index; // 0xBC
	private SeasonStatsData m_SeasonStatsData; // 0xC0
	private UIModelCSLadderMatch m_ModelCSLadderMatch; // 0xC8
	private UIModelLadderMatch m_ModelLadderMatch; // 0xD0

	// Methods

	// RVA: 0x3F9672C Offset: 0x3F9672C VA: 0x3F9672C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F967D8 Offset: 0x3F967D8 VA: 0x3F967D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F96C34 Offset: 0x3F96C34 VA: 0x3F96C34 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3F95B8C Offset: 0x3F95B8C VA: 0x3F95B8C
	public void SetViewData(SeasonStatsData ladderMatchdata) { }

	// RVA: 0x3F9967C Offset: 0x3F9967C VA: 0x3F9967C
	private void RefreshRating(double rating, uint raingEnableGames, NDBAPALGBFN gameMode, uint goldMedalCnt = 0, uint silverMedalCnt = 0) { }

	// RVA: 0x3F99E44 Offset: 0x3F99E44 VA: 0x3F99E44
	private void RefreshMedalGoldLabel(UILabel goldLabel, uint goldCnt) { }

	// RVA: 0x3F9795C Offset: 0x3F9795C VA: 0x3F9795C
	private void RefreshCSData(bool isCurrentSeason, uint seasonId) { }

	// RVA: 0x3F987EC Offset: 0x3F987EC VA: 0x3F987EC
	private void RefreshPeriodicData() { }

	// RVA: 0x3F96C98 Offset: 0x3F96C98 VA: 0x3F96C98
	private void RefreshBRData(bool isCurrentSeason, uint seasonId) { }

	// RVA: 0x3F98DF8 Offset: 0x3F98DF8 VA: 0x3F98DF8
	private void RefreshCSPeakData(bool isCurrentSeason, uint seasonId) { }

	// RVA: 0x3F99EF8 Offset: 0x3F99EF8 VA: 0x3F99EF8
	private void OnCSRankRatingTipClick() { }

	// RVA: 0x3F9A0BC Offset: 0x3F9A0BC VA: 0x3F9A0BC
	private void OnBRRankRatingTipClick() { }

	// RVA: 0x3F9A280 Offset: 0x3F9A280 VA: 0x3F9A280
	private void OnShareBtnClick() { }

	// RVA: 0x3F95CFC Offset: 0x3F95CFC VA: 0x3F95CFC
	public void SetShareBtnState(bool show) { }

	// RVA: 0x3F96118 Offset: 0x3F96118 VA: 0x3F96118
	public void SetAnimState(bool show) { }

	// RVA: 0x3F957F4 Offset: 0x3F957F4 VA: 0x3F957F4
	public void PlayAnim() { }

	// RVA: 0x3F9A348 Offset: 0x3F9A348 VA: 0x3F9A348 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3F9A3E0 Offset: 0x3F9A3E0 VA: 0x3F9A3E0 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3F9A4E0 Offset: 0x3F9A4E0 VA: 0x3F9A4E0 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3F9A578 Offset: 0x3F9A578 VA: 0x3F9A578
	public void .ctor() { }

	// RVA: 0x3F9A610 Offset: 0x3F9A610 VA: 0x3F9A610
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F9A618 Offset: 0x3F9A618 VA: 0x3F9A618
	public void <>iFixBaseProxy_OnUIDestory() { }
}
