// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIActivityPopWindowBase : UINaviPopController // TypeDefIndex: 15397
{

	// Fields
	internal const int CollectionTabDepthOffset = 64;
	private UIActivityMasterView m_View; // 0x130
	private Dictionary<int, UIActivityBaseController> m_Contents; // 0x138
	private Dictionary<int, int> m_ContentCategories; // 0x140
	private int m_CurrentTabIndex; // 0x148
	private int m_CurrentCategory; // 0x14C
	protected Dictionary<uint, int> m_TabTypeActivityCategoryMap; // 0x150
	public static ResourceID m_UIResourceID; // 0x0
	protected float m_RequestTimeout; // 0x158
	protected int m_CurrentType; // 0x15C
	private int m_TabSpace; // 0x160
	protected List<UIActivityPopWindowBase.CategoryTabData> m_CategoryDatas; // 0x168
	private UIActivityPopWindowBase.GoToArgs m_GoToArgs; // 0x170
	[CompilerGenerated]
	private string <CurrentCategoryTitle>k__BackingField; // 0x178
	[CompilerGenerated]
	private uint <PendingSelectItemId>k__BackingField; // 0x180
	private List<StandardTopTabItemViewData> m_TabDataList; // 0x188
	private UIStandardTopTabController m_TabCtrl; // 0x190

	// Properties
	public string CurrentCategoryTitle { get; set; }
	public uint PendingSelectItemId { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1979718 Offset: 0x1979718 VA: 0x1979718
	public string get_CurrentCategoryTitle() { }

	[CompilerGenerated]
	// RVA: 0x1979720 Offset: 0x1979720 VA: 0x1979720
	private void set_CurrentCategoryTitle(string value) { }

	[CompilerGenerated]
	// RVA: 0x197972C Offset: 0x197972C VA: 0x197972C
	public uint get_PendingSelectItemId() { }

	[CompilerGenerated]
	// RVA: 0x1979734 Offset: 0x1979734 VA: 0x1979734
	private void set_PendingSelectItemId(uint value) { }

	// RVA: 0x197973C Offset: 0x197973C VA: 0x197973C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19799A8 Offset: 0x19799A8 VA: 0x19799A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1979AC0 Offset: 0x1979AC0 VA: 0x1979AC0
	protected Transform ContentMountPoint() { }

	// RVA: 0x1979B28 Offset: 0x1979B28 VA: 0x1979B28 Slot: 78
	public virtual void UpdateUI() { }

	// RVA: 0x197A4D8 Offset: 0x197A4D8 VA: 0x197A4D8 Slot: 79
	public virtual void UpdateUIByRefresh() { }

	// RVA: 0x197A940 Offset: 0x197A940 VA: 0x197A940 Slot: 80
	public virtual void PrepareTopTabData() { }

	// RVA: 0x1979D10 Offset: 0x1979D10 VA: 0x1979D10
	private void CreateTopTabs(bool isRefresh = false) { }

	// RVA: 0x197AAF4 Offset: 0x197AAF4 VA: 0x197AAF4 Slot: 81
	protected virtual int GetDefaultTabIndex() { }

	// RVA: 0x197AB7C Offset: 0x197AB7C VA: 0x197AB7C
	public void UpdateTabs() { }

	// RVA: 0x197AF50 Offset: 0x197AF50 VA: 0x197AF50
	protected UIActivityPopWindowBase.CategoryTabData GetCurCategoryData() { }

	// RVA: 0x197A248 Offset: 0x197A248 VA: 0x197A248
	public void GotoSpecificCategory(int categoryType, uint id, bool needScroll = true) { }

	// RVA: 0x197B1DC Offset: 0x197B1DC VA: 0x197B1DC
	public void GotoSpecificTCategoryByTabType(uint tabTabType, uint id) { }

	// RVA: 0x197B324 Offset: 0x197B324 VA: 0x197B324
	private void TopTabSelected(int index) { }

	// RVA: 0x197B7BC Offset: 0x197B7BC VA: 0x197B7BC
	private void OnCdnAdProcessed() { }

	// RVA: 0x197A994 Offset: 0x197A994 VA: 0x197A994
	private string GetTopTabUnselectedIconCdnUrl(UIActivityPopWindowBase.CategoryTabData data) { }

	// RVA: 0x197A7B0 Offset: 0x197A7B0 VA: 0x197A7B0
	private void ApplyLeftTabCdnSkin(UIActivityBaseController content, UIActivityPopWindowBase.CategoryTabData data) { }

	// RVA: 0x197BA8C Offset: 0x197BA8C VA: 0x197BA8C
	private uint GetTopTabType(UIActivityPopWindowBase.CategoryTabData data) { }

	// RVA: 0x197BB20 Offset: 0x197BB20 VA: 0x197BB20 Slot: 82
	protected virtual void OnMainTabSelect(UIActivityPopWindowBase.CategoryTabData data) { }

	// RVA: 0x197BB7C Offset: 0x197BB7C VA: 0x197BB7C
	public void SetCollectionTabForeground(bool active) { }

	// RVA: 0x197B6C8 Offset: 0x197B6C8 VA: 0x197B6C8
	private void HideCurrentContent() { }

	// RVA: 0x197B134 Offset: 0x197B134 VA: 0x197B134
	protected UIActivityBaseController GetCurrentContent() { }

	// RVA: 0x197B018 Offset: 0x197B018 VA: 0x197B018
	private void ShowHighestPriorityTab() { }

	// RVA: 0x197BD74 Offset: 0x197BD74 VA: 0x197BD74 Slot: 83
	protected virtual int GetTabPriority(UIActivityPopWindowBase.CategoryTabData tabData) { }

	// RVA: 0x197BDD0 Offset: 0x197BDD0 VA: 0x197BDD0
	private void OnActivityGotoClick() { }

	// RVA: 0x197B268 Offset: 0x197B268 VA: 0x197B268
	public int TabType2ActivityCategory(uint tabType) { }

	// RVA: 0x197AD98 Offset: 0x197AD98 VA: 0x197AD98
	public uint ActivityCategory2TabType(int category) { }

	// RVA: 0x197BEF8 Offset: 0x197BEF8 VA: 0x197BEF8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x197C020 Offset: 0x197C020 VA: 0x197C020 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x197C148 Offset: 0x197C148 VA: 0x197C148
	public void .ctor() { }

	// RVA: 0x197C338 Offset: 0x197C338 VA: 0x197C338
	private static void .cctor() { }

	// RVA: 0x197C3B4 Offset: 0x197C3B4 VA: 0x197C3B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x197C3BC Offset: 0x197C3BC VA: 0x197C3BC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x197C3C4 Offset: 0x197C3C4 VA: 0x197C3C4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x197C3CC Offset: 0x197C3CC VA: 0x197C3CC
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GoToArgs // TypeDefIndex: 15393
{

	// Fields
	public int categoryType; // 0x10
	public uint id; // 0x14

	// Methods

	// RVA: 0x197B010 Offset: 0x197B010 VA: 0x197B010
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected sealed class ContentCreator : MulticastDelegate // TypeDefIndex: 15394
{

	// Methods

	// RVA: 0x197C434 Offset: 0x197C434 VA: 0x197C434
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x197C4D4 Offset: 0x197C4D4 VA: 0x197C4D4 Slot: 13
	public virtual UIActivityBaseController Invoke();

	// RVA: 0x197C4E8 Offset: 0x197C4E8 VA: 0x197C4E8 Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x197C540 Offset: 0x197C540 VA: 0x197C540 Slot: 15
	public virtual UIActivityBaseController EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class CategoryTabData // TypeDefIndex: 15395
{

	// Fields
	public UIActivityPopWindowBase.ContentCreator content; // 0x10
	public string title; // 0x18
	public string icon; // 0x20
	public ETipsType redPoint; // 0x28
	public object data; // 0x30
	public string colorValue; // 0x38
	public string selectLine; // 0x40
	public uint prioritySelectItemID; // 0x48
	public int optActivityCategory; // 0x4C
	public uint sort_id; // 0x50
	public string iconCdnUrl; // 0x58
	public string selectBgCdnUrl; // 0x60
	public uint SortIdRedTips; // 0x68
	public uint table_type; // 0x6C
	public ulong start_time; // 0x70
	public uint event_id; // 0x78
	public Action onButtonClick; // 0x80

	// Methods

	// RVA: 0x197C54C Offset: 0x197C54C VA: 0x197C54C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 15396
{

	// Fields
	public int categoryType; // 0x10

	// Methods

	// RVA: 0x197B008 Offset: 0x197B008 VA: 0x197B008
	public void .ctor() { }

	// RVA: 0x197C554 Offset: 0x197C554 VA: 0x197C554
	internal bool <GotoSpecificCategory>b__0(UIActivityPopWindowBase.CategoryTabData e) { }
}
