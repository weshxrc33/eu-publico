// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanSearchController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 20087
{

	// Fields
	private AutoPopup m_AutoPopup; // 0x128
	private UIClanSearchView m_View; // 0x130
	private UIModelClan m_ModelClan; // 0x138
	private UIModelUser m_ModelUser; // 0x140
	private UIModelQRCode m_ModelQRCode; // 0x148
	private const int COOLDOWN_SECONDS = 5;
	private const int SEARCH_COOLDOWN_SEC = 1;
	private CountDownConfig config; // 0x150
	private CountDownConfig m_SearchConfig; // 0x158
	private int CLAN_ID_LENGTH_MIN; // 0x160
	private const int FILTER_COUNTDOWN_SECONDS = 5;
	private uint m_FilterCallID; // 0x164
	private string m_regionSelected; // 0x168
	private string m_styleSelected; // 0x170
	private string[] m_SloganLabels; // 0x178
	private uint m_Area; // 0x180
	private EClanApproval m_ApprovalState; // 0x184
	private uint m_ClanLevel; // 0x188
	private uint m_ClanMemNum; // 0x18C
	private List<uint> m_Tags; // 0x190
	private bool m_IsRefreshEnable; // 0x198
	private bool m_IsSearchEnable; // 0x199
	private ClanInfo m_CurSelectItemClanInfo; // 0x1A0
	private EClanSearchOpenState m_OpenState; // 0x1A8
	private List<UIClanListItemController> m_Items; // 0x1B0
	private UIClanBriefBoxController m_BriefBoxController; // 0x1B8
	private bool m_HasSetNaviBar; // 0x1C0

	// Properties
	public ClanInfo CurSelectItemClanInfo { get; }

	// Methods

	// RVA: 0x2F22380 Offset: 0x2F22380 VA: 0x2F22380
	public ClanInfo get_CurSelectItemClanInfo() { }

	// RVA: 0x2F223E0 Offset: 0x2F223E0 VA: 0x2F223E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F2248C Offset: 0x2F2248C VA: 0x2F2248C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F235C0 Offset: 0x2F235C0 VA: 0x2F235C0 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2F23930 Offset: 0x2F23930 VA: 0x2F23930 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F23AB0 Offset: 0x2F23AB0 VA: 0x2F23AB0
	private void Update() { }

	// RVA: 0x2F23B18 Offset: 0x2F23B18 VA: 0x2F23B18
	private void OnClickFilter() { }

	// RVA: 0x2F23DE4 Offset: 0x2F23DE4 VA: 0x2F23DE4
	private void OnSearchPopMenuClick(ClanFilterInfo ctx) { }

	// RVA: 0x2F24040 Offset: 0x2F24040 VA: 0x2F24040
	private void OnQRScanBtnClick() { }

	// RVA: 0x2F23E78 Offset: 0x2F23E78 VA: 0x2F23E78
	private void OnChoose() { }

	// RVA: 0x2F23470 Offset: 0x2F23470 VA: 0x2F23470
	private void RefreshFilterResult() { }

	// RVA: 0x2F22DF8 Offset: 0x2F22DF8 VA: 0x2F22DF8
	private void FilterCountDown() { }

	// RVA: 0x2F22D10 Offset: 0x2F22D10 VA: 0x2F22D10
	private void InFilterCDTime(bool isInTime) { }

	// RVA: 0x2F24164 Offset: 0x2F24164 VA: 0x2F24164
	private void OnFilterClanList() { }

	// RVA: 0x2F24260 Offset: 0x2F24260 VA: 0x2F24260
	public void ReadyShowAssistClanInviteView() { }

	// RVA: 0x2F2430C Offset: 0x2F2430C VA: 0x2F2430C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F24714 Offset: 0x2F24714 VA: 0x2F24714 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: -1 Offset: -1
	private void RefreshClanList<DataType>(List<DataType> clanList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79CE660 Offset: 0x79CE660 VA: 0x79CE660
	|-UIClanSearchController.RefreshClanList<object>
	|
	|-RVA: 0x79CE870 Offset: 0x79CE870 VA: 0x79CE870
	|-UIClanSearchController.RefreshClanList<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x2F247D4 Offset: 0x2F247D4 VA: 0x2F247D4
	private void OnBtnClanCreated() { }

	// RVA: 0x2F22F6C Offset: 0x2F22F6C VA: 0x2F22F6C
	private void OnBtnClanRefresh() { }

	// RVA: 0x2F24954 Offset: 0x2F24954 VA: 0x2F24954
	private void OnCountDownStarted() { }

	// RVA: 0x2F233B0 Offset: 0x2F233B0 VA: 0x2F233B0
	private void OnCountDownFinished() { }

	// RVA: 0x2F24A10 Offset: 0x2F24A10 VA: 0x2F24A10
	private void OnBtnClanSearch() { }

	// RVA: 0x2F24D6C Offset: 0x2F24D6C VA: 0x2F24D6C
	public void SearchClanById(string clanId) { }

	// RVA: 0x2F24DE8 Offset: 0x2F24DE8 VA: 0x2F24DE8
	private void OnInputChanged() { }

	// RVA: 0x2F24E94 Offset: 0x2F24E94 VA: 0x2F24E94
	private void OnBtnInputClear() { }

	// RVA: 0x2F24F30 Offset: 0x2F24F30 VA: 0x2F24F30
	private void OnSearchCountDownStarted() { }

	// RVA: 0x2F24FF0 Offset: 0x2F24FF0 VA: 0x2F24FF0
	private void OnSearchCountDownFinished() { }

	// RVA: 0x2F250B4 Offset: 0x2F250B4 VA: 0x2F250B4 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2F25238 Offset: 0x2F25238 VA: 0x2F25238 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2F253C0 Offset: 0x2F253C0 VA: 0x2F253C0
	private void RefreshClanDetail(ClanInfo info) { }

	// RVA: 0x2F25540 Offset: 0x2F25540 VA: 0x2F25540
	private void OnClanItemStateChanged(ClanInfo ctx) { }

	// RVA: 0x2F255BC Offset: 0x2F255BC VA: 0x2F255BC
	private static void GotoClanLeaderboard() { }

	// RVA: 0x2F23810 Offset: 0x2F23810 VA: 0x2F23810
	private void PrepareTopBarTokens() { }

	// RVA: 0x2F2578C Offset: 0x2F2578C VA: 0x2F2578C Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x2F2587C Offset: 0x2F2587C VA: 0x2F2587C
	public void .ctor() { }

	// RVA: 0x2F25AEC Offset: 0x2F25AEC VA: 0x2F25AEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F25AF4 Offset: 0x2F25AF4 VA: 0x2F25AF4
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2F25AFC Offset: 0x2F25AFC VA: 0x2F25AFC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2F25B04 Offset: 0x2F25B04 VA: 0x2F25B04
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}
