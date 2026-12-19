// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityStandardController : UIActivityBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15429
{

	// Fields
	private UIActivityStandardView m_View; // 0xB0
	private List<ActivityGroupDesc> m_GroupDescs; // 0xB8
	private ActivityGroupDesc m_SelectedGroup; // 0xC0
	private ActivityGroupDesc m_LastEaterGroup; // 0xC8
	private UIActivityCollectionEventController m_LastEasterContent; // 0xD0
	private IUIActivityContent m_Content; // 0xD8
	private UIModelActivity m_ModelActivity; // 0xE0
	private UIModelFriendReunion m_ModelFriendReunion; // 0xE8
	private UIModelTenth_Special_Sys m_ModelTenthSpecial; // 0xF0
	private List<StandardTabItemViewData> m_TabDataList; // 0xF8
	private UIStandardTabController m_TabCtrl; // 0x100
	private List<ActivityGroupDesc> m_GroupDescsOrgin; // 0x108

	// Methods

	// RVA: 0x199C9B8 Offset: 0x199C9B8 VA: 0x199C9B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x199CA5C Offset: 0x199CA5C VA: 0x199CA5C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x199CCE8 Offset: 0x199CCE8 VA: 0x199CCE8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x199CD58 Offset: 0x199CD58 VA: 0x199CD58 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x199CDB4 Offset: 0x199CDB4 VA: 0x199CDB4 Slot: 56
	public override uint GetCurrentSelectedGroupId() { }

	// RVA: 0x199CE24 Offset: 0x199CE24 VA: 0x199CE24
	public void ActivityGroupSelected(int descIndex) { }

	// RVA: 0x199DF8C Offset: 0x199DF8C VA: 0x199DF8C Slot: 57
	public override void SetData(object data) { }

	// RVA: 0x199F038 Offset: 0x199F038 VA: 0x199F038
	private int GetDefaultSelectIndex() { }

	// RVA: 0x199EEE0 Offset: 0x199EEE0 VA: 0x199EEE0
	private void RefreshTabRedPoints() { }

	// RVA: 0x199F2FC Offset: 0x199F2FC VA: 0x199F2FC Slot: 61
	public override void RefreshLeftTabData(object data) { }

	// RVA: 0x199FE24 Offset: 0x199FE24 VA: 0x199FE24
	private void LogAnniversary10CollectionTabClick() { }

	// RVA: 0x199ED0C Offset: 0x199ED0C VA: 0x199ED0C
	private static bool IsTenthSpecialEventsSubType(ClientActivityDesc desc) { }

	// RVA: 0x199ED84 Offset: 0x199ED84 VA: 0x199ED84
	private bool CanShowActivityDescInEvents(ClientActivityDesc desc) { }

	// RVA: 0x199FF60 Offset: 0x199FF60 VA: 0x199FF60
	public void UpdateTabData(int tabIndex) { }

	// RVA: 0x199EDFC Offset: 0x199EDFC VA: 0x199EDFC
	private static bool HasAnniversary10WebSubGosPos(ActivityGroupDesc groupDesc) { }

	// RVA: 0x19A008C Offset: 0x19A008C VA: 0x19A008C
	private static void LogAnniversary10WebSubTabClick(ActivityGroupDesc groupDesc) { }

	// RVA: 0x19A0218 Offset: 0x19A0218 VA: 0x19A0218 Slot: 58
	public override void SelectItem(uint id, bool needScroll = true) { }

	// RVA: 0x19A0378 Offset: 0x19A0378 VA: 0x19A0378 Slot: 59
	public override void OnPanelDepthChanged() { }

	// RVA: 0x19A051C Offset: 0x19A051C VA: 0x19A051C Slot: 60
	public override void Reload() { }

	// RVA: 0x19A07AC Offset: 0x19A07AC VA: 0x19A07AC
	public void UpdateSideGroup(uint groupId, bool needScroll = true) { }

	// RVA: 0x199D4D0 Offset: 0x199D4D0 VA: 0x199D4D0
	private IUIActivityContent OpenActivityContent(ActivityGroupDesc desc) { }

	// RVA: 0x19A0A80 Offset: 0x19A0A80 VA: 0x19A0A80
	protected IUIActivityContent OpenActivityADFullContent(ActivityGroupDesc desc) { }

	// RVA: 0x19A0F88 Offset: 0x19A0F88 VA: 0x19A0F88
	private bool IsADFullTemplateStyle(uint actStyle) { }

	// RVA: 0x19A0C10 Offset: 0x19A0C10 VA: 0x19A0C10
	private void SetSubBg(bool isADfull) { }

	// RVA: 0x19A1040 Offset: 0x19A1040 VA: 0x19A1040 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19A1230 Offset: 0x19A1230 VA: 0x19A1230 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x199DDA4 Offset: 0x199DDA4 VA: 0x199DDA4
	private void SetCollectionTabForeground(bool active) { }

	// RVA: 0x199D2E4 Offset: 0x199D2E4 VA: 0x199D2E4
	private void CloseOldContent() { }

	// RVA: 0x19A12E0 Offset: 0x19A12E0 VA: 0x19A12E0 Slot: 63
	public override void OnVisibilityChange(bool isVisible) { }

	// RVA: 0x19A1348 Offset: 0x19A1348 VA: 0x19A1348 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x19A15FC Offset: 0x19A15FC VA: 0x19A15FC Slot: 62
	public override void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x19A171C Offset: 0x19A171C VA: 0x19A171C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19A1820 Offset: 0x19A1820 VA: 0x19A1820
	private bool <Reload>b__30_0(ActivityGroupDesc e) { }

	[CompilerGenerated]
	// RVA: 0x19A1850 Offset: 0x19A1850 VA: 0x19A1850
	private bool <UpdateSideGroup>b__31_0(ActivityGroupDesc e) { }

	[CompilerGenerated]
	// RVA: 0x19A1880 Offset: 0x19A1880 VA: 0x19A1880
	private bool <SetSubBg>b__35_0(AdvertDesc e) { }

	// RVA: 0x19A18B0 Offset: 0x19A18B0 VA: 0x19A18B0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19A18B8 Offset: 0x19A18B8 VA: 0x19A18B8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19A18C0 Offset: 0x19A18C0 VA: 0x19A18C0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x19A18C8 Offset: 0x19A18C8 VA: 0x19A18C8
	public uint <>iFixBaseProxy_GetCurrentSelectedGroupId() { }

	// RVA: 0x19A18D0 Offset: 0x19A18D0 VA: 0x19A18D0
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x19A18D8 Offset: 0x19A18D8 VA: 0x19A18D8
	public void <>iFixBaseProxy_RefreshLeftTabData(object P0) { }

	// RVA: 0x19A18E0 Offset: 0x19A18E0 VA: 0x19A18E0
	public void <>iFixBaseProxy_SelectItem(uint P0, bool P1) { }

	// RVA: 0x19A18E8 Offset: 0x19A18E8 VA: 0x19A18E8
	public void <>iFixBaseProxy_OnPanelDepthChanged() { }

	// RVA: 0x19A18F0 Offset: 0x19A18F0 VA: 0x19A18F0
	public void <>iFixBaseProxy_Reload() { }

	// RVA: 0x19A18F8 Offset: 0x19A18F8 VA: 0x19A18F8
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0) { }

	// RVA: 0x19A1900 Offset: 0x19A1900 VA: 0x19A1900
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x19A1908 Offset: 0x19A1908 VA: 0x19A1908
	public void <>iFixBaseProxy_OnPopUpWindowListChange(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15423
{

	// Fields
	public static readonly UIActivityStandardController.<>c <>9; // 0x0
	public static Predicate<StandardTabItemViewData> <>9__19_0; // 0x8

	// Methods

	// RVA: 0x19A1910 Offset: 0x19A1910 VA: 0x19A1910
	private static void .cctor() { }

	// RVA: 0x19A1974 Offset: 0x19A1974 VA: 0x19A1974
	public void .ctor() { }

	// RVA: 0x19A197C Offset: 0x19A197C VA: 0x19A197C
	internal bool <GetDefaultSelectIndex>b__19_0(StandardTabItemViewData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 15424
{

	// Fields
	public ActivityGroupDesc webGroup; // 0x10

	// Methods

	// RVA: 0x199EED8 Offset: 0x199EED8 VA: 0x199EED8
	public void .ctor() { }

	// RVA: 0x19A1994 Offset: 0x19A1994 VA: 0x19A1994
	internal void <SetData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 15425
{

	// Fields
	public uint pendingId; // 0x10

	// Methods

	// RVA: 0x19BE00C Offset: 0x19BE00C VA: 0x19BE00C
	public void .ctor() { }

	// RVA: 0x19BE014 Offset: 0x19BE014 VA: 0x19BE014
	internal bool <GetDefaultSelectIndex>b__1(ActivityGroupDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 15426
{

	// Fields
	public ActivityGroupDesc webGroup; // 0x10

	// Methods

	// RVA: 0x19BE038 Offset: 0x19BE038 VA: 0x19BE038
	public void .ctor() { }

	// RVA: 0x19BE040 Offset: 0x19BE040 VA: 0x19BE040
	internal void <RefreshLeftTabData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 15427
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x19BE04C Offset: 0x19BE04C VA: 0x19BE04C
	public void .ctor() { }

	// RVA: 0x19BE054 Offset: 0x19BE054 VA: 0x19BE054
	internal bool <SelectItem>b__0(ActivityGroupDesc e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 15428
{

	// Fields
	public UINetworkTexture networkTexture; // 0x10

	// Methods

	// RVA: 0x19BE078 Offset: 0x19BE078 VA: 0x19BE078
	public void .ctor() { }

	// RVA: 0x19BE080 Offset: 0x19BE080 VA: 0x19BE080
	internal void <SetSubBg>b__1() { }
}
