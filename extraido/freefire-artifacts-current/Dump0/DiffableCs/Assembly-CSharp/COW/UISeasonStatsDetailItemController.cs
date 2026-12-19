// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UISeasonStatsDetailItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 23452
{

	// Fields
	private UISeasonStatsDetailItemView m_View; // 0xB0
	private UIBRRankIconController m_BRRankIconController; // 0xB8
	private UICSRankIconController m_CSRankIconController; // 0xC0
	private UICSPeakTournamentRankIconController m_CSPeakTournamentRankIconController; // 0xC8
	private UIModelPeriodicLadderMatch m_ModelLadderMatchPeriodic; // 0xD0
	public bool IsArrowOpen; // 0xD8
	public int Index; // 0xDC
	public uint SeasonId; // 0xE0
	public JAOINJHFCPM matchMode; // 0xE4
	private uint m_PreGroupMode; // 0xE8
	private Vector3 m_CSRankIconContainerOriPos; // 0xEC

	// Methods

	// RVA: 0x3FC5580 Offset: 0x3FC5580 VA: 0x3FC5580
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FC562C Offset: 0x3FC562C VA: 0x3FC562C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FC5A24 Offset: 0x3FC5A24 VA: 0x3FC5A24
	private void OnBRExtendBtnClick() { }

	// RVA: 0x3FC5C00 Offset: 0x3FC5C00 VA: 0x3FC5C00
	private void OnCSExtendBtnClick() { }

	// RVA: 0x3FC5AFC Offset: 0x3FC5AFC VA: 0x3FC5AFC
	public void RefreshBtnArrow() { }

	// RVA: 0x3FC5CD8 Offset: 0x3FC5CD8 VA: 0x3FC5CD8
	public void SetExtendBtnState(bool show) { }

	// RVA: 0x3FC5DA8 Offset: 0x3FC5DA8 VA: 0x3FC5DA8
	public void SetViewData(SeasonStatsData ladderMatchdata) { }

	// RVA: 0x3FC6890 Offset: 0x3FC6890 VA: 0x3FC6890
	private void RefreshCSData(bool isCurrentSeason, uint seasonId) { }

	// RVA: 0x3FC706C Offset: 0x3FC706C VA: 0x3FC706C
	private void RefreshPeriodicData() { }

	// RVA: 0x3FC6080 Offset: 0x3FC6080 VA: 0x3FC6080
	private void RefreshBRData(bool isCurrentSeason, uint seasonId) { }

	// RVA: 0x3FC7500 Offset: 0x3FC7500 VA: 0x3FC7500
	private void RefreshCSPeakTournamentData(bool isCurrentSeason, uint seasonId) { }

	// RVA: 0x3FC7BE8 Offset: 0x3FC7BE8 VA: 0x3FC7BE8
	public void PlayAnim(float from) { }

	// RVA: 0x3FC7CBC Offset: 0x3FC7CBC VA: 0x3FC7CBC Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3FC7D54 Offset: 0x3FC7D54 VA: 0x3FC7D54 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3FC7E5C Offset: 0x3FC7E5C VA: 0x3FC7E5C Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3FC7F10 Offset: 0x3FC7F10 VA: 0x3FC7F10
	public void .ctor() { }

	// RVA: 0x3FC7F98 Offset: 0x3FC7F98 VA: 0x3FC7F98
	public void <>iFixBaseProxy_OnUIInit() { }
}
