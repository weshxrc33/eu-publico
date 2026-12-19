// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityFeaturesStandardController : UIActivityBaseController // TypeDefIndex: 15333
{

	// Fields
	private UIActivityStandardView m_View; // 0xB0
	private List<ActivityFeaturesDesc> m_Features; // 0xB8
	private ActivityFeaturesDesc m_SelectedFeature; // 0xC0
	private IUIActivityContent m_Content; // 0xC8
	private UIModelActivity m_ModelActivity; // 0xD0
	private List<StandardTabItemViewData> m_TabDataList; // 0xD8
	private UIStandardTabController m_TabCtrl; // 0xE0
	private uint m_CurrentSelectedGroupId; // 0xE8

	// Methods

	// RVA: 0x19443B0 Offset: 0x19443B0 VA: 0x19443B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1944454 Offset: 0x1944454 VA: 0x1944454 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1944644 Offset: 0x1944644 VA: 0x1944644 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19446A0 Offset: 0x19446A0 VA: 0x19446A0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x19446FC Offset: 0x19446FC VA: 0x19446FC
	public void ActivityFeatureSelected(int descIndex) { }

	// RVA: 0x1944A58 Offset: 0x1944A58 VA: 0x1944A58 Slot: 57
	public override void SetData(object data) { }

	// RVA: 0x1944FE0 Offset: 0x1944FE0 VA: 0x1944FE0
	private int GetDefaultSelectIndex() { }

	// RVA: 0x1944E8C Offset: 0x1944E8C VA: 0x1944E8C
	private void RefreshTabRedPoints() { }

	// RVA: 0x19452F0 Offset: 0x19452F0 VA: 0x19452F0 Slot: 56
	public override uint GetCurrentSelectedGroupId() { }

	// RVA: 0x1945348 Offset: 0x1945348 VA: 0x1945348 Slot: 58
	public override void SelectItem(uint id, bool needScroll = true) { }

	// RVA: 0x1945464 Offset: 0x1945464 VA: 0x1945464
	public void UpdateTabData(int tabIndex) { }

	// RVA: 0x19454C8 Offset: 0x19454C8 VA: 0x19454C8 Slot: 59
	public override void OnPanelDepthChanged() { }

	// RVA: 0x1945604 Offset: 0x1945604 VA: 0x1945604 Slot: 60
	public override void Reload() { }

	// RVA: 0x1945730 Offset: 0x1945730 VA: 0x1945730 Slot: 63
	public override void OnVisibilityChange(bool isVisible) { }

	// RVA: 0x1945798 Offset: 0x1945798 VA: 0x1945798 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x19457F4 Offset: 0x19457F4 VA: 0x19457F4 Slot: 62
	public override void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x1945914 Offset: 0x1945914 VA: 0x1945914
	public void .ctor() { }

	// RVA: 0x19459A0 Offset: 0x19459A0 VA: 0x19459A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19459A8 Offset: 0x19459A8 VA: 0x19459A8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19459B0 Offset: 0x19459B0 VA: 0x19459B0
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x19459B8 Offset: 0x19459B8 VA: 0x19459B8
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x19459C0 Offset: 0x19459C0 VA: 0x19459C0
	public uint <>iFixBaseProxy_GetCurrentSelectedGroupId() { }

	// RVA: 0x19459C8 Offset: 0x19459C8 VA: 0x19459C8
	public void <>iFixBaseProxy_SelectItem(uint P0, bool P1) { }

	// RVA: 0x19459D0 Offset: 0x19459D0 VA: 0x19459D0
	public void <>iFixBaseProxy_OnPanelDepthChanged() { }

	// RVA: 0x19459D8 Offset: 0x19459D8 VA: 0x19459D8
	public void <>iFixBaseProxy_Reload() { }

	// RVA: 0x19459E0 Offset: 0x19459E0 VA: 0x19459E0
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0) { }

	// RVA: 0x19459E8 Offset: 0x19459E8 VA: 0x19459E8
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x19459F0 Offset: 0x19459F0 VA: 0x19459F0
	public void <>iFixBaseProxy_OnPopUpWindowListChange(bool P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15331
{

	// Fields
	public static readonly UIActivityFeaturesStandardController.<>c <>9; // 0x0
	public static Predicate<StandardTabItemViewData> <>9__14_0; // 0x8

	// Methods

	// RVA: 0x19459F8 Offset: 0x19459F8 VA: 0x19459F8
	private static void .cctor() { }

	// RVA: 0x1945A5C Offset: 0x1945A5C VA: 0x1945A5C
	public void .ctor() { }

	// RVA: 0x1945A64 Offset: 0x1945A64 VA: 0x1945A64
	internal bool <GetDefaultSelectIndex>b__14_0(StandardTabItemViewData e) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 15332
{

	// Fields
	public uint pendingId; // 0x10

	// Methods

	// RVA: 0x1945A7C Offset: 0x1945A7C VA: 0x1945A7C
	public void .ctor() { }

	// RVA: 0x1945A84 Offset: 0x1945A84 VA: 0x1945A84
	internal bool <GetDefaultSelectIndex>b__1(ActivityFeaturesDesc e) { }
}
