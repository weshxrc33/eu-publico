// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITailorEntranceController : UINavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 19265
{

	// Fields
	private UITailorEntranceView m_View; // 0x128
	private UIModelTailor m_ModelTailor; // 0x130
	private bool m_NeedRefreshView; // 0x138
	private ETailorTabType m_CurrentTab; // 0x13C
	private UIStandardTabController m_TabCtrl; // 0x140
	private List<StandardTabItemViewData> m_TabDataList; // 0x148
	private UIModelInventory m_ModelInventory; // 0x150

	// Methods

	// RVA: 0x2B11F28 Offset: 0x2B11F28 VA: 0x2B11F28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2B12268 Offset: 0x2B12268 VA: 0x2B12268 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2B125A0 Offset: 0x2B125A0 VA: 0x2B125A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2B1264C Offset: 0x2B1264C VA: 0x2B1264C
	private void RefreshView() { }

	// RVA: 0x2B1277C Offset: 0x2B1277C VA: 0x2B1277C
	private void RequestListItemChannelinfo(List<TailorSettingDesc> tailorSettings) { }

	// RVA: 0x2B12BCC Offset: 0x2B12BCC VA: 0x2B12BCC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2B12C70 Offset: 0x2B12C70 VA: 0x2B12C70 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x2B12EBC Offset: 0x2B12EBC VA: 0x2B12EBC
	private void InitTabData() { }

	// RVA: 0x2B122D4 Offset: 0x2B122D4 VA: 0x2B122D4
	private void OpenLeftTab() { }

	// RVA: 0x2B132BC Offset: 0x2B132BC VA: 0x2B132BC
	private void SetTabBP() { }

	// RVA: 0x2B1333C Offset: 0x2B1333C VA: 0x2B1333C
	private void SetTabLegend() { }

	// RVA: 0x2B133BC Offset: 0x2B133BC VA: 0x2B133BC
	private void SetTabIP() { }

	// RVA: 0x2B1343C Offset: 0x2B1343C VA: 0x2B1343C Slot: 79
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2B1369C Offset: 0x2B1369C VA: 0x2B1369C Slot: 80
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2B13704 Offset: 0x2B13704 VA: 0x2B13704 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2B13A8C Offset: 0x2B13A8C VA: 0x2B13A8C Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2B13AFC Offset: 0x2B13AFC VA: 0x2B13AFC
	public void .ctor() { }

	// RVA: 0x2B13BB4 Offset: 0x2B13BB4 VA: 0x2B13BB4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2B13BBC Offset: 0x2B13BBC VA: 0x2B13BBC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2B13BC4 Offset: 0x2B13BC4 VA: 0x2B13BC4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2B13BCC Offset: 0x2B13BCC VA: 0x2B13BCC
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}
