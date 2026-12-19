// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIVirtualBrandController : UINavigationController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 23991
{

	// Fields
	private BitArrayBoolean m_bIsDataReady; // 0x128
	private UIVirtualBrandView m_view; // 0x130
	private UIModelVirtualBrand m_model; // 0x138
	private List<UIVirtualBrandItemController> m_gridItems; // 0x140
	private const uint IS_DATA_READY_DESC = 1;
	private const uint IS_DATA_READY_INFO = 2;
	private const int GRID_OR_EASYLIST_COUNT_LIMIT = 4;
	public const string HELP_RULE_STRING = "T_36_DY_VB_RULES";
	public const string TITLE_NAME = "T_36_DY_VIRTUALBRAND";

	// Methods

	// RVA: 0x421D2EC Offset: 0x421D2EC VA: 0x421D2EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x421D514 Offset: 0x421D514 VA: 0x421D514 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x421D760 Offset: 0x421D760 VA: 0x421D760
	private void RefreshEasyList() { }

	// RVA: 0x421DBC4 Offset: 0x421DBC4 VA: 0x421DBC4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x421DD40 Offset: 0x421DD40 VA: 0x421DD40 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x421DDA0 Offset: 0x421DDA0 VA: 0x421DDA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x421DE4C Offset: 0x421DE4C VA: 0x421DE4C Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x421DF84 Offset: 0x421DF84 VA: 0x421DF84 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x421E010 Offset: 0x421E010 VA: 0x421E010 Slot: 79
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x421E0F0 Offset: 0x421E0F0 VA: 0x421E0F0 Slot: 80
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x421E160 Offset: 0x421E160 VA: 0x421E160
	public void .ctor() { }

	// RVA: 0x421E258 Offset: 0x421E258 VA: 0x421E258
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x421E260 Offset: 0x421E260 VA: 0x421E260
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x421E268 Offset: 0x421E268 VA: 0x421E268
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x421E270 Offset: 0x421E270 VA: 0x421E270
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }
}
