// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfileOccupationController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23127
{

	// Fields
	private UIProfileOccupationView m_View; // 0xB0
	private UICirclePieChartController m_PieChartCtrl; // 0xB8
	private UIOccupationDetailInfoItemController m_DetailInfoItemCtrl; // 0xC0
	private List<UIProfileOccupationItemController> m_Items; // 0xC8
	private List<CirclePieChartData> m_PieChartDatas; // 0xD0
	private List<OccupationItemViewData> m_ItemsViewDatas; // 0xD8
	private OccupationDetailInfo m_ShownInfo; // 0xE0
	private GameObject BANNEROU; // 0xE8
	private ulong m_AccountId; // 0xF0
	private uint m_DelayCall; // 0xF8
	private OccpuationData m_Data; // 0x100
	private UIModelProfile m_ModelProfile; // 0x108
	private UIPopMenuBigController m_CareerMenu; // 0x110
	private List<string> m_CareerStrList; // 0x118
	private string m_CareerSelected; // 0x120
	private Vector3 CenterTargetScale; // 0x128
	private Vector3 CirclePieOffset; // 0x134
	private Vector3 CirclePieChartTargetScale; // 0x140
	private uint m_ShowingMatchMode; // 0x14C

	// Properties
	public uint ShowingMatchMode { get; }

	// Methods

	// RVA: 0x3E2413C Offset: 0x3E2413C VA: 0x3E2413C
	public uint get_ShowingMatchMode() { }

	// RVA: 0x3E2419C Offset: 0x3E2419C VA: 0x3E2419C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E24248 Offset: 0x3E24248 VA: 0x3E24248 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E24740 Offset: 0x3E24740 VA: 0x3E24740 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3E2480C Offset: 0x3E2480C VA: 0x3E2480C
	private void GenerateModeBrMenu() { }

	// RVA: 0x3E24C44 Offset: 0x3E24C44 VA: 0x3E24C44
	private void OnCareerMenuSelect(object obj) { }

	// RVA: 0x3E258B0 Offset: 0x3E258B0 VA: 0x3E258B0
	public void RefreshViewDataBR() { }

	// RVA: 0x3E25B98 Offset: 0x3E25B98 VA: 0x3E25B98
	public void RefreshViewDataCS() { }

	// RVA: 0x3E25C08 Offset: 0x3E25C08 VA: 0x3E25C08
	public void RefreshViewDataCSPEAK() { }

	// RVA: 0x3E25920 Offset: 0x3E25920 VA: 0x3E25920
	private void InitPopMenu() { }

	// RVA: 0x3E25C78 Offset: 0x3E25C78 VA: 0x3E25C78
	private void UpdatePopMenuAnchor() { }

	// RVA: 0x3E24EFC Offset: 0x3E24EFC VA: 0x3E24EFC
	private void RefreshViewData() { }

	// RVA: 0x3E26E68 Offset: 0x3E26E68 VA: 0x3E26E68
	public void OnItemsClicked(uint clickedId) { }

	// RVA: 0x3E26360 Offset: 0x3E26360 VA: 0x3E26360
	private bool IsCurShowingMatchModeSeasonOK() { }

	// RVA: 0x3E272F0 Offset: 0x3E272F0 VA: 0x3E272F0
	public void OnItemChosenClicked(uint chosenId) { }

	// RVA: 0x3E26150 Offset: 0x3E26150 VA: 0x3E26150
	private bool TryShowCirclePieChart() { }

	// RVA: 0x3E25DD8 Offset: 0x3E25DD8 VA: 0x3E25DD8
	private void GetItemViewData() { }

	// RVA: 0x3E274F8 Offset: 0x3E274F8 VA: 0x3E274F8
	private void GenreateItemViewData(OccupationDetailInfo data, uint matchMode, bool isSeason) { }

	// RVA: 0x3E27D34 Offset: 0x3E27D34 VA: 0x3E27D34
	private NameplateViewData GetNamesplateData(uint occupationId, OccupationDetailInfo data, string title) { }

	// RVA: 0x3E28FA4 Offset: 0x3E28FA4 VA: 0x3E28FA4
	private string GetWeaponName(uint id) { }

	// RVA: 0x3E2908C Offset: 0x3E2908C VA: 0x3E2908C
	private void ShowSelfOnlyUI() { }

	// RVA: 0x3E291E8 Offset: 0x3E291E8 VA: 0x3E291E8
	private void OnCheckBoxTipsClicked() { }

	// RVA: 0x3E2932C Offset: 0x3E2932C VA: 0x3E2932C
	private void OnCheckBoxClicked() { }

	// RVA: 0x3E26C9C Offset: 0x3E26C9C VA: 0x3E26C9C
	private void RefreshCheckBoxStates() { }

	// RVA: 0x3E29608 Offset: 0x3E29608 VA: 0x3E29608
	private void OnHelpBtnClicked() { }

	// RVA: 0x3E297D8 Offset: 0x3E297D8 VA: 0x3E297D8
	private void OnShareBtnClicked() { }

	// RVA: 0x3E29904 Offset: 0x3E29904 VA: 0x3E29904
	public void OnShareDataReady() { }

	// RVA: 0x3E29A1C Offset: 0x3E29A1C VA: 0x3E29A1C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3E29BE4 Offset: 0x3E29BE4 VA: 0x3E29BE4 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3E2A230 Offset: 0x3E2A230 VA: 0x3E2A230 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3E2A508 Offset: 0x3E2A508 VA: 0x3E2A508
	public void SetAccountID(ulong accountID) { }

	// RVA: 0x3E26658 Offset: 0x3E26658 VA: 0x3E26658
	private void ShowSeasonBanner() { }

	// RVA: 0x3E2A574 Offset: 0x3E2A574 VA: 0x3E2A574
	private void OnShowBanner() { }

	// RVA: 0x3E2A7C0 Offset: 0x3E2A7C0 VA: 0x3E2A7C0
	private static int GetOccupationItemDataScore(uint id) { }

	// RVA: 0x3E2A844 Offset: 0x3E2A844 VA: 0x3E2A844 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E2A904 Offset: 0x3E2A904 VA: 0x3E2A904 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E2A990 Offset: 0x3E2A990 VA: 0x3E2A990
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3E2ACC8 Offset: 0x3E2ACC8 VA: 0x3E2ACC8
	private void <OnShareDataReady>b__46_0() { }

	// RVA: 0x3E2ADDC Offset: 0x3E2ADDC VA: 0x3E2ADDC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E2ADE4 Offset: 0x3E2ADE4 VA: 0x3E2ADE4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3E2ADEC Offset: 0x3E2ADEC VA: 0x3E2ADEC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3E2ADF4 Offset: 0x3E2ADF4 VA: 0x3E2ADF4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3E2ADFC Offset: 0x3E2ADFC VA: 0x3E2ADFC
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23126
{

	// Fields
	public static readonly UIProfileOccupationController.<>c <>9; // 0x0
	public static Comparison<OccupationItemViewData> <>9__31_0; // 0x8
	public static Comparison<OccupationItemViewData> <>9__31_1; // 0x10
	public static Comparison<CirclePieChartData> <>9__31_2; // 0x18
	public static Comparison<CirclePieChartData> <>9__37_0; // 0x20

	// Methods

	// RVA: 0x3E2AE04 Offset: 0x3E2AE04 VA: 0x3E2AE04
	private static void .cctor() { }

	// RVA: 0x3E2AE68 Offset: 0x3E2AE68 VA: 0x3E2AE68
	public void .ctor() { }

	// RVA: 0x3E2AE70 Offset: 0x3E2AE70 VA: 0x3E2AE70
	internal int <RefreshViewData>b__31_0(OccupationItemViewData x, OccupationItemViewData y) { }

	// RVA: 0x3E2AEC0 Offset: 0x3E2AEC0 VA: 0x3E2AEC0
	internal int <RefreshViewData>b__31_1(OccupationItemViewData x, OccupationItemViewData y) { }

	// RVA: 0x3E2AEF0 Offset: 0x3E2AEF0 VA: 0x3E2AEF0
	internal int <RefreshViewData>b__31_2(CirclePieChartData x, CirclePieChartData y) { }

	// RVA: 0x3E2AF20 Offset: 0x3E2AF20 VA: 0x3E2AF20
	internal int <GenreateItemViewData>b__37_0(CirclePieChartData x, CirclePieChartData y) { }
}
