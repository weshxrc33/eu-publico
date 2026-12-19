// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGameModeCSPeakTournamentInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20971
{

	// Fields
	private UIGameModeCSPeakTournamentInfoView m_View; // 0xB0
	private UIModelCSPeakTournamentLadderMatch m_ModelCSPeakTournamentLadderMatch; // 0xB8
	private UICSPeakTournamentRankIconController m_CSPeakTournamentRankIconCtrl; // 0xC0
	private List<MapModeData> m_DataList; // 0xC8
	private UIModelMapOpeningInfo m_ModelMap; // 0xD0
	private MapModeData m_SelectedMapModeData; // 0xD8
	private UICSRankStarIconController m_CSRankStarIconCtrl; // 0xE0
	private bool m_IsCsPeakSeasonCountDown; // 0xE8
	private uint m_SeasonEndDelayCallId; // 0xEC

	// Methods

	// RVA: 0x3344334 Offset: 0x3344334 VA: 0x3344334
	public static ResourceID GetResourceID() { }

	// RVA: 0x33443E8 Offset: 0x33443E8 VA: 0x33443E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x334471C Offset: 0x334471C VA: 0x334471C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3344788 Offset: 0x3344788 VA: 0x3344788
	private void CancelSeasonEndDelayCall() { }

	// RVA: 0x3344844 Offset: 0x3344844 VA: 0x3344844
	public void SetUIData(List<MapModeData> dataList) { }

	// RVA: 0x3344930 Offset: 0x3344930 VA: 0x3344930
	private void SetViewData() { }

	// RVA: 0x33451BC Offset: 0x33451BC VA: 0x33451BC
	private void RefreshSeasonNotice() { }

	// RVA: 0x3345604 Offset: 0x3345604 VA: 0x3345604
	private void OnSeasonEndCountDownFinished() { }

	// RVA: 0x3345674 Offset: 0x3345674 VA: 0x3345674
	private void OnMapBtnClick() { }

	// RVA: 0x33459B0 Offset: 0x33459B0 VA: 0x33459B0
	private void OnHelperBtnClick() { }

	// RVA: 0x3345BAC Offset: 0x3345BAC VA: 0x3345BAC Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3345C8C Offset: 0x3345C8C VA: 0x3345C8C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3345D18 Offset: 0x3345D18 VA: 0x3345D18
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3345DA0 Offset: 0x3345DA0 VA: 0x3345DA0
	private void <SetViewData>b__14_2() { }

	[CompilerGenerated]
	// RVA: 0x3345DA4 Offset: 0x3345DA4 VA: 0x3345DA4
	private void <SetViewData>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x3345DE4 Offset: 0x3345DE4 VA: 0x3345DE4
	private void <SetViewData>b__14_1() { }

	// RVA: 0x3345E24 Offset: 0x3345E24 VA: 0x3345E24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3345E2C Offset: 0x3345E2C VA: 0x3345E2C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
