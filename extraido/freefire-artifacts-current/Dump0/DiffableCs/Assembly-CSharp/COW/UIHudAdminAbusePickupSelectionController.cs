// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbusePickupSelectionController : UIHudCatagoryRangeShopController // TypeDefIndex: 15801
{

	// Fields
	private const int MaxPickupTypeCount = 3;
	private const int PickupBackgroundWidth = 1085;
	private const float PickupContainerX = 90;
	private const string PickupTitleLocKey = "T_55_D_ADMINABUSE_COMMON3";
	private const string PickupLimitLocKey = "T_55_D_ADMINABUSE_PICKUP_LIMIT";
	private const string GenericMaxItemLocKey = "T_47_SD_PROCE_MAXITEM";
	private const string GenericNoItemLocKey = "T_47_SD_PROCE_NOITEM";
	private readonly List<PIGKOBJBJMP> m_AllConfigs; // 0x150
	private readonly List<HDIHAHNCKDM> m_Tabs; // 0x158
	private readonly List<HDIHAHNCKDM> m_Catagories; // 0x160
	private readonly Dictionary<uint, uint> m_TabWeaponBoxIDs; // 0x168
	private readonly List<uint> m_SelectedItemIDs; // 0x170
	private uint m_CurrentTabID; // 0x178
	private uint m_CurrentCatagoryID; // 0x17C
	private bool m_HasCurrentCatagories; // 0x180
	private Action<List<PIGKOBJBJMP>> m_OnObtain; // 0x188
	private readonly Vector3 m_ContainerNormalPos; // 0x190
	private readonly Vector3 m_ContainerTabPos; // 0x19C
	private UIWidget m_PickupBackground; // 0x1A8

	// Methods

	// RVA: 0x1AE2F64 Offset: 0x1AE2F64 VA: 0x1AE2F64
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AE3008 Offset: 0x1AE3008 VA: 0x1AE3008 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1AE313C Offset: 0x1AE313C VA: 0x1AE313C Slot: 56
	protected override void ConfigureView() { }

	// RVA: 0x1AE37C4 Offset: 0x1AE37C4 VA: 0x1AE37C4 Slot: 57
	protected override bool ShouldCreateItemDescController() { }

	// RVA: 0x1AE3818 Offset: 0x1AE3818 VA: 0x1AE3818 Slot: 58
	protected override bool UseTrainingShopEvents() { }

	// RVA: 0x1AE386C Offset: 0x1AE386C VA: 0x1AE386C Slot: 59
	protected override void OnCloseButtonClick() { }

	// RVA: 0x1AE38C8 Offset: 0x1AE38C8 VA: 0x1AE38C8 Slot: 61
	protected override bool OnEscapeClick() { }

	// RVA: 0x1AE394C Offset: 0x1AE394C VA: 0x1AE394C Slot: 60
	protected override void InitTableTemplate() { }

	// RVA: 0x1AE3A24 Offset: 0x1AE3A24 VA: 0x1AE3A24 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1AE3B9C Offset: 0x1AE3B9C VA: 0x1AE3B9C
	public void BoostDepthAboveAdminAbusePanel() { }

	// RVA: 0x1AE3CF0 Offset: 0x1AE3CF0 VA: 0x1AE3CF0
	public void SetViewData(Action<List<PIGKOBJBJMP>> onObtain, IList<uint> selectedItemIDs) { }

	// RVA: 0x1AE436C Offset: 0x1AE436C VA: 0x1AE436C
	internal bool IsPickupSelected(uint itemID) { }

	// RVA: 0x1AE4738 Offset: 0x1AE4738 VA: 0x1AE4738 Slot: 63
	protected override void RefreshTab() { }

	// RVA: 0x1AE4E3C Offset: 0x1AE4E3C VA: 0x1AE4E3C Slot: 65
	protected override void OnTabSelect(uint tabID) { }

	// RVA: 0x1AE4EB4 Offset: 0x1AE4EB4 VA: 0x1AE4EB4 Slot: 64
	protected override void OnCatagorySelect(uint catagoryID) { }

	// RVA: 0x1AE3558 Offset: 0x1AE3558 VA: 0x1AE3558
	private void ApplyTabLayout(bool hasTabs) { }

	// RVA: 0x1AE52A0 Offset: 0x1AE52A0 VA: 0x1AE52A0
	private void ConfigurePickupBackground() { }

	// RVA: 0x1AE5588 Offset: 0x1AE5588 VA: 0x1AE5588 Slot: 62
	protected override void RefreshCatagory() { }

	// RVA: 0x1AE5044 Offset: 0x1AE5044 VA: 0x1AE5044
	private void RefreshItemList() { }

	// RVA: 0x1AE5AB8 Offset: 0x1AE5AB8 VA: 0x1AE5AB8
	private bool IsCurrentTabConfig(PIGKOBJBJMP config) { }

	// RVA: 0x1AE5998 Offset: 0x1AE5998 VA: 0x1AE5998
	private bool HasConfigForCatagory(uint tabID, uint weaponBoxID, uint catagoryID) { }

	// RVA: 0x1AE4F40 Offset: 0x1AE4F40 VA: 0x1AE4F40
	private bool ContainsCatagory(uint catagoryID) { }

	// RVA: 0x1AE5BC4 Offset: 0x1AE5BC4 VA: 0x1AE5BC4
	private void OnPickupItemClicked(PIGKOBJBJMP config) { }

	// RVA: 0x1AE44BC Offset: 0x1AE44BC VA: 0x1AE44BC
	private void RefreshPickupSelectionState() { }

	// RVA: 0x1AE5ED0 Offset: 0x1AE5ED0 VA: 0x1AE5ED0 Slot: 66
	protected override void OnPurChaseClicked() { }

	// RVA: 0x1AE6130 Offset: 0x1AE6130 VA: 0x1AE6130
	private void ShowNoItemTip() { }

	// RVA: 0x1AE5DC0 Offset: 0x1AE5DC0 VA: 0x1AE5DC0
	private void ShowLimitTip() { }

	// RVA: 0x1AE62FC Offset: 0x1AE62FC VA: 0x1AE62FC
	private void ShowTip(string tip) { }

	// RVA: 0x1AE444C Offset: 0x1AE444C VA: 0x1AE444C
	private bool HasConfig(uint itemID) { }

	// RVA: 0x1AE61E0 Offset: 0x1AE61E0 VA: 0x1AE61E0
	private PIGKOBJBJMP FindConfig(uint itemID) { }

	// RVA: 0x1AE6470 Offset: 0x1AE6470 VA: 0x1AE6470
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1AE662C Offset: 0x1AE662C VA: 0x1AE662C
	private UITable2.IUITable2Item <InitTableTemplate>b__26_0() { }

	// RVA: 0x1AE6694 Offset: 0x1AE6694 VA: 0x1AE6694
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1AE669C Offset: 0x1AE669C VA: 0x1AE669C
	public void <>iFixBaseProxy_ConfigureView() { }

	// RVA: 0x1AE66A4 Offset: 0x1AE66A4 VA: 0x1AE66A4
	public bool <>iFixBaseProxy_ShouldCreateItemDescController() { }

	// RVA: 0x1AE66AC Offset: 0x1AE66AC VA: 0x1AE66AC
	public bool <>iFixBaseProxy_UseTrainingShopEvents() { }

	// RVA: 0x1AE66B4 Offset: 0x1AE66B4 VA: 0x1AE66B4
	public void <>iFixBaseProxy_OnCloseButtonClick() { }

	// RVA: 0x1AE66BC Offset: 0x1AE66BC VA: 0x1AE66BC
	public bool <>iFixBaseProxy_OnEscapeClick() { }

	// RVA: 0x1AE66C4 Offset: 0x1AE66C4 VA: 0x1AE66C4
	public void <>iFixBaseProxy_InitTableTemplate() { }

	// RVA: 0x1AE66CC Offset: 0x1AE66CC VA: 0x1AE66CC
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1AE66D4 Offset: 0x1AE66D4 VA: 0x1AE66D4
	public void <>iFixBaseProxy_RefreshTab() { }

	// RVA: 0x1AE66DC Offset: 0x1AE66DC VA: 0x1AE66DC
	public void <>iFixBaseProxy_OnTabSelect(uint P0) { }

	// RVA: 0x1AE66E4 Offset: 0x1AE66E4 VA: 0x1AE66E4
	public void <>iFixBaseProxy_OnCatagorySelect(uint P0) { }

	// RVA: 0x1AE66EC Offset: 0x1AE66EC VA: 0x1AE66EC
	public void <>iFixBaseProxy_RefreshCatagory() { }

	// RVA: 0x1AE66F4 Offset: 0x1AE66F4 VA: 0x1AE66F4
	public void <>iFixBaseProxy_OnPurChaseClicked() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class DeferredPickupItem : UITable2.IUITable2Item // TypeDefIndex: 15800
{

	// Fields
	private readonly UIHudAdminAbusePickupSelectionController m_Owner; // 0x10
	private UIHudAdminAbusePickupSelectionItemController m_View; // 0x18
	private UIBaseScene.AsyncUICreationRequest m_Request; // 0x20
	private bool m_Visible; // 0x28
	private Vector2 m_Position; // 0x2C
	private int m_Index; // 0x34
	private object m_Data; // 0x38
	private object m_ViewState; // 0x40
	private uint m_Version; // 0x48

	// Methods

	// RVA: 0x1AE66FC Offset: 0x1AE66FC VA: 0x1AE66FC
	public void .ctor(UIHudAdminAbusePickupSelectionController owner) { }

	// RVA: 0x1AE6730 Offset: 0x1AE6730 VA: 0x1AE6730 Slot: 4
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x1AE6A3C Offset: 0x1AE6A3C VA: 0x1AE6A3C Slot: 5
	public void SetPosition(Vector2 position) { }

	// RVA: 0x1AE6BC4 Offset: 0x1AE6BC4 VA: 0x1AE6BC4 Slot: 6
	public void SetTable2Visible(bool visible) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 15799
{

	// Fields
	public uint version; // 0x10
	public UIHudAdminAbusePickupSelectionController.DeferredPickupItem <>4__this; // 0x18

	// Methods

	// RVA: 0x1AE6F40 Offset: 0x1AE6F40 VA: 0x1AE6F40
	public void .ctor() { }

	// RVA: 0x1AE6FB0 Offset: 0x1AE6FB0 VA: 0x1AE6FB0
	internal bool <SetTable2Visible>b__0() { }

	// RVA: 0x1AE7088 Offset: 0x1AE7088 VA: 0x1AE7088
	internal void <SetTable2Visible>b__1(UIBaseController controller) { }
}
