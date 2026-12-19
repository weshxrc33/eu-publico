// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCUserCenterController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 18951
{

	// Fields
	private UIUGCUserCenterView m_View; // 0x128
	private UIModelSceneEdit m_Model; // 0x130
	private UIModelCraftlandProfile m_ModelCraftlandProfile; // 0x138
	private UIUGCUserCenterLevelInfoController m_LevelInfoCtrl; // 0x140
	private UIUGCUserCenterCollectionController m_CollectionCtrl; // 0x148
	private UIUGCUserCenterHistoryPlayedController m_HistoryPlayedCtrl; // 0x150
	private UIUGCUserCenterFollowController m_FollowCtrl; // 0x158
	private bool m_IsFeedBackInCD; // 0x160
	private bool m_IsUpdatingFollowedCreatorListViewedAt; // 0x161
	private UIUGCUserCenterController.TabEnum m_CurrentTab; // 0x164

	// Methods

	// RVA: 0x296FA00 Offset: 0x296FA00 VA: 0x296FA00
	public static ResourceID GetResourceID() { }

	// RVA: 0x296FAB4 Offset: 0x296FAB4 VA: 0x296FAB4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2970540 Offset: 0x2970540 VA: 0x2970540 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2970DCC Offset: 0x2970DCC VA: 0x2970DCC Slot: 59
	public override void OnWillPopToNavigation(Type targetType, UIBaseNavigationController previousNavigation) { }

	// RVA: 0x2970FA4 Offset: 0x2970FA4 VA: 0x2970FA4
	private void OnBtnCloseClick() { }

	// RVA: 0x2971064 Offset: 0x2971064 VA: 0x2971064
	private void OnTabBtnSelectCallback(UIToggleButton button) { }

	// RVA: 0x29711A8 Offset: 0x29711A8 VA: 0x29711A8
	private void OnChildTabSortChange(string oldSortStr, string newSortStr) { }

	// RVA: 0x2970C70 Offset: 0x2970C70 VA: 0x2970C70
	public void TraceEventLogger(string oldTabStr, string oldSortStr, string newTabStr, string newSortStr, UINavigationUtil.UINavigationFrom ui_from = 0) { }

	// RVA: 0x2970AD8 Offset: 0x2970AD8 VA: 0x2970AD8
	private string GetCurSortStr(UIUGCUserCenterController.TabEnum tabIndex) { }

	// RVA: 0x2970838 Offset: 0x2970838 VA: 0x2970838
	public void ShowTab(UIUGCUserCenterController.TabEnum tabIndex) { }

	// RVA: 0x2970900 Offset: 0x2970900 VA: 0x2970900
	private void RefreshTabBtnSelectedState(UIUGCUserCenterController.TabEnum tabIndex) { }

	// RVA: 0x29713B4 Offset: 0x29713B4 VA: 0x29713B4
	private void RefreshFollowRedMarkerPrompt() { }

	// RVA: 0x297131C Offset: 0x297131C VA: 0x297131C
	private void UpdateFollowedCreatorListViewedAtIfNeeded() { }

	// RVA: 0x29714C4 Offset: 0x29714C4 VA: 0x29714C4
	private void OnFeedBackBtnClick() { }

	// RVA: 0x297035C Offset: 0x297035C VA: 0x297035C
	public void RefreshFeedBackBtn() { }

	// RVA: 0x29718AC Offset: 0x29718AC VA: 0x29718AC
	private void OnSettingBtnClick() { }

	// RVA: 0x29719C4 Offset: 0x29719C4 VA: 0x29719C4
	private void OnTabHelpBtnClick() { }

	// RVA: 0x2971F98 Offset: 0x2971F98 VA: 0x2971F98 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x29720A0 Offset: 0x29720A0 VA: 0x29720A0 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x297212C Offset: 0x297212C VA: 0x297212C
	public void .ctor() { }

	// RVA: 0x29721B4 Offset: 0x29721B4 VA: 0x29721B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x29721BC Offset: 0x29721BC VA: 0x29721BC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x29721C4 Offset: 0x29721C4 VA: 0x29721C4
	public void <>iFixBaseProxy_OnWillPopToNavigation(Type P0, UIBaseNavigationController P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TabEnum // TypeDefIndex: 18950
{

	// Fields
	public int value__; // 0x0
	public const UIUGCUserCenterController.TabEnum Subscribe = 0;
	public const UIUGCUserCenterController.TabEnum History = 1;
	public const UIUGCUserCenterController.TabEnum Follow = 2;
}
