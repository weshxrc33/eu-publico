// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfileHistoryHighestTitleController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23116
{

	// Fields
	private UIProfileHistoryHighestTitleView m_View; // 0xB0
	private UIModelLeaderBoardTitle m_ModelLeaderBoardTitle; // 0xB8
	private UIModelProfile m_ModelProfile; // 0xC0
	private UIModelWeaponPower m_ModelWeaponPower; // 0xC8
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0xD0
	private List<HighestTitleShowParams> m_BRHighestWeaponTitleShowParams; // 0xD8
	private List<HighestTitleShowParams> m_CSHighestWeaponTitleShowParams; // 0xE0
	private HighestTitleShowParams m_BRHighestRankTitleParam; // 0xE8
	private HighestTitleShowParams m_CSHighestRankTitleParam; // 0xF0
	private HighestTitleShowParams m_CSHighestPeakTitleParam; // 0xF8
	private UIProfileHistoryHighestTitleItemController m_RankItemController; // 0x100
	private UIProfileHistoryHighestTitleItemController m_PeakItemController; // 0x108
	private List<UIProfileHistoryHighestTitleItemController> m_WeaponItemControllers; // 0x110
	private NDBAPALGBFN m_CurrentGameMode; // 0x118
	private bool m_IsHideTitle; // 0x11C
	private bool m_IsShowTitle; // 0x11D
	private ulong m_AccountId; // 0x120
	private bool AreaLeaderboardTitleRecordReady; // 0x128

	// Properties
	private HighestTitleShowParams CurrentRankTitleParam { get; }
	private HighestTitleShowParams CurrentPeakTitleParam { get; }
	private List<HighestTitleShowParams> CurrentWeaponTitleParams { get; }

	// Methods

	// RVA: 0x3E14C6C Offset: 0x3E14C6C VA: 0x3E14C6C
	private HighestTitleShowParams get_CurrentRankTitleParam() { }

	// RVA: 0x3E14D00 Offset: 0x3E14D00 VA: 0x3E14D00
	private HighestTitleShowParams get_CurrentPeakTitleParam() { }

	// RVA: 0x3E14D7C Offset: 0x3E14D7C VA: 0x3E14D7C
	private List<HighestTitleShowParams> get_CurrentWeaponTitleParams() { }

	// RVA: 0x3E14E10 Offset: 0x3E14E10 VA: 0x3E14E10
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E14EBC Offset: 0x3E14EBC VA: 0x3E14EBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E1546C Offset: 0x3E1546C VA: 0x3E1546C
	public void SetAccountId(ulong accoundId) { }

	// RVA: 0x3E154E0 Offset: 0x3E154E0 VA: 0x3E154E0
	public void RefreshData() { }

	// RVA: 0x3E16AF4 Offset: 0x3E16AF4 VA: 0x3E16AF4
	private void OnGoPosBtn() { }

	// RVA: 0x3E16CD0 Offset: 0x3E16CD0 VA: 0x3E16CD0
	private void OnShareBtnClick() { }

	// RVA: 0x3E16E2C Offset: 0x3E16E2C VA: 0x3E16E2C
	private void OnChooseBRClick() { }

	// RVA: 0x3E16F4C Offset: 0x3E16F4C VA: 0x3E16F4C
	private void OnChooseCSClick() { }

	// RVA: 0x3E156B0 Offset: 0x3E156B0 VA: 0x3E156B0
	public void RefreshView() { }

	// RVA: 0x3E1706C Offset: 0x3E1706C VA: 0x3E1706C Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3E170DC Offset: 0x3E170DC VA: 0x3E170DC Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3E17260 Offset: 0x3E17260 VA: 0x3E17260 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3E17424 Offset: 0x3E17424 VA: 0x3E17424 Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3E17510 Offset: 0x3E17510 VA: 0x3E17510 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3E175CC Offset: 0x3E175CC VA: 0x3E175CC Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3E17724 Offset: 0x3E17724 VA: 0x3E17724
	public void .ctor() { }

	// RVA: 0x3E177DC Offset: 0x3E177DC VA: 0x3E177DC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E177E4 Offset: 0x3E177E4 VA: 0x3E177E4
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3E177EC Offset: 0x3E177EC VA: 0x3E177EC
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
