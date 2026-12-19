// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanSearchPopController : UIPopupWindowController // TypeDefIndex: 20090
{

	// Fields
	private const string m_DefaultText = "TXT_SETTING_AIDER_ALLON";
	protected UIClanSearchPopView m_View; // 0xF0
	protected UIModelClan m_ModelClan; // 0xF8
	protected UIModelLeaderBoard m_ModelLeaderBoard; // 0x100
	private Dictionary<uint, List<ClanTagData>> m_DictTypeToData; // 0x108
	private Dictionary<uint, UIClanTagItemController> m_DictSingleSelectTag; // 0x110
	private Dictionary<uint, UIClanTagItemController> m_DictMultiSelectTag; // 0x118
	protected UIPopMenuSmallControler m_SelectRegionCountryPopMenuSmallCtrl; // 0x120
	protected UIPopMenuSmallControler m_SelectRegionProvincePopMenuSmallCtrl; // 0x128
	protected UIPopMenuSmallControler m_SelectRegionCityPopMenuSmallCtrl; // 0x130
	protected UIPopMenuSmallControler m_SelectApprovalModePopMenuSmallCtrl; // 0x138
	protected UIPopMenuSmallControler m_SelectClanLevelPopMenuSmallCtrl; // 0x140
	protected UIPopMenuSmallControler m_SelectActivitiesPopMenuSmallCtrl; // 0x148
	protected UIPopMenuSmallControler m_SelectMainTagPopMenuSmallCtrl; // 0x150
	private uint m_AreaCountryId; // 0x158
	private uint m_AreaProvinceId; // 0x15C
	private uint m_AreaCityId; // 0x160
	private uint m_AreaId; // 0x164
	private EClanApproval m_ApprovalState; // 0x168
	private uint m_ClanLevel; // 0x16C
	private uint m_MainTag; // 0x170
	private uint m_ActivitiesTag; // 0x174
	private List<uint> m_Tags; // 0x178
	private string m_InRegionText; // 0x180

	// Methods

	// RVA: 0x2F25B14 Offset: 0x2F25B14 VA: 0x2F25B14
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F23D14 Offset: 0x2F23D14 VA: 0x2F23D14
	public void SetData(UIWidget widget, uint areaId) { }

	// RVA: 0x2F2682C Offset: 0x2F2682C VA: 0x2F2682C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F25BC0 Offset: 0x2F25BC0 VA: 0x2F25BC0
	private void InitPopMenus() { }

	// RVA: 0x2F26C10 Offset: 0x2F26C10 VA: 0x2F26C10
	private void InitTags() { }

	// RVA: 0x2F26C78 Offset: 0x2F26C78 VA: 0x2F26C78
	private void InitData() { }

	// RVA: 0x2F27064 Offset: 0x2F27064 VA: 0x2F27064
	private void InitView() { }

	// RVA: 0x2F275F8 Offset: 0x2F275F8 VA: 0x2F275F8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F27668 Offset: 0x2F27668 VA: 0x2F27668
	protected void GenerateCountryMenuData() { }

	// RVA: 0x2F27ACC Offset: 0x2F27ACC VA: 0x2F27ACC
	private void OnCountrySelected(object obj) { }

	// RVA: 0x2F27D94 Offset: 0x2F27D94 VA: 0x2F27D94
	protected void GenerateProvinceMenuData() { }

	// RVA: 0x2F281FC Offset: 0x2F281FC VA: 0x2F281FC
	private void OnProvinceSelected(object obj) { }

	// RVA: 0x2F28404 Offset: 0x2F28404 VA: 0x2F28404
	protected void GenerateCityMenuData() { }

	// RVA: 0x2F2886C Offset: 0x2F2886C VA: 0x2F2886C
	private void OnCitySelected(object obj) { }

	// RVA: 0x2F28934 Offset: 0x2F28934 VA: 0x2F28934
	protected void GenerateApprovalMenuData() { }

	// RVA: 0x2F28E28 Offset: 0x2F28E28 VA: 0x2F28E28
	private void OnApprovalSelected(object obj) { }

	// RVA: 0x2F28EF0 Offset: 0x2F28EF0 VA: 0x2F28EF0
	private void GenerateLevelMenuData() { }

	// RVA: 0x2F29280 Offset: 0x2F29280 VA: 0x2F29280
	private void OnLevelSelected(object obj) { }

	// RVA: 0x2F29348 Offset: 0x2F29348 VA: 0x2F29348
	private void GenerateMainTagData() { }

	// RVA: 0x2F298BC Offset: 0x2F298BC VA: 0x2F298BC
	private void OnMainTagSelected(object obj) { }

	// RVA: 0x2F29A60 Offset: 0x2F29A60 VA: 0x2F29A60
	private void GenerateActivitiesData() { }

	// RVA: 0x2F29FD4 Offset: 0x2F29FD4 VA: 0x2F29FD4
	private void OnActivitiesSelected(object obj) { }

	// RVA: 0x2F2A178 Offset: 0x2F2A178 VA: 0x2F2A178
	private void OnTagSelected(UiClanTagStateChangedContext ctx) { }

	// RVA: 0x2F2A2DC Offset: 0x2F2A2DC VA: 0x2F2A2DC
	private void OnSearchClick() { }

	// RVA: 0x2F2A450 Offset: 0x2F2A450 VA: 0x2F2A450 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x2F2A4B0 Offset: 0x2F2A4B0 VA: 0x2F2A4B0
	public void .ctor() { }

	// RVA: 0x2F2A608 Offset: 0x2F2A608 VA: 0x2F2A608
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F2A610 Offset: 0x2F2A610 VA: 0x2F2A610
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2F2A618 Offset: 0x2F2A618 VA: 0x2F2A618
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }
}
