// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileOverviewCardInfoItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 23133
{

	// Fields
	private UIProfileOverviewCardInfoItemView m_View; // 0xB0
	private UIScrollView m_RankScrollView; // 0xB8
	private UIDragScrollView m_RankDragScrollView; // 0xC0
	private readonly List<UILadderMatchSeasonCertificationMedalController> m_MedalCtrls; // 0xC8

	// Methods

	// RVA: 0x3E30B14 Offset: 0x3E30B14 VA: 0x3E30B14
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E30BC8 Offset: 0x3E30BC8 VA: 0x3E30BC8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E30DFC Offset: 0x3E30DFC VA: 0x3E30DFC
	public void SetViewData(ProfileOverviewRowData data) { }

	// RVA: 0x3E30314 Offset: 0x3E30314 VA: 0x3E30314
	public void BindRankScrollView(UIScrollView rankScrollView) { }

	// RVA: 0x3E31134 Offset: 0x3E31134 VA: 0x3E31134
	private void EnsureRankDragScrollView() { }

	// RVA: 0x3E31560 Offset: 0x3E31560 VA: 0x3E31560
	private void RefreshSeasonCertMedals(JAOINJHFCPM matchMode, ulong accountId) { }

	// RVA: 0x3E312AC Offset: 0x3E312AC VA: 0x3E312AC
	private void RefreshHistorySeasonCertMedals(JAOINJHFCPM matchMode, List<RankingCertificationSummary> summaries) { }

	// RVA: 0x3E317E8 Offset: 0x3E317E8 VA: 0x3E317E8
	private UILadderMatchSeasonCertificationMedalController GetOrCreateMedal(int index) { }

	// RVA: 0x3E31A2C Offset: 0x3E31A2C VA: 0x3E31A2C
	private void HideSurplusMedals(int usedCount) { }

	// RVA: 0x3E31B18 Offset: 0x3E31B18 VA: 0x3E31B18
	private void OnSeasonCertClick() { }

	// RVA: 0x3E31D48 Offset: 0x3E31D48 VA: 0x3E31D48 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3E31DE0 Offset: 0x3E31DE0 VA: 0x3E31DE0 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3E31ED8 Offset: 0x3E31ED8 VA: 0x3E31ED8 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3E31F70 Offset: 0x3E31F70 VA: 0x3E31F70
	public void .ctor() { }

	// RVA: 0x3E32028 Offset: 0x3E32028 VA: 0x3E32028
	public void <>iFixBaseProxy_OnUIInit() { }
}
