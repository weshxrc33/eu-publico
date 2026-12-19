// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3SubTabMainController : UIBaseController, IEasyList // TypeDefIndex: 18127
{

	// Fields
	private UINewPlayerV3SubTabMainView m_View; // 0xB0
	private List<NewPlayerSubTabData> m_SubTabDataList; // 0xB8
	private Action<int> m_SubTabCallBack; // 0xC0

	// Methods

	// RVA: 0x264A9B8 Offset: 0x264A9B8 VA: 0x264A9B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x264AA64 Offset: 0x264AA64 VA: 0x264AA64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x264AC38 Offset: 0x264AC38 VA: 0x264AC38 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x264AC9C Offset: 0x264AC9C VA: 0x264AC9C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x264AD00 Offset: 0x264AD00 VA: 0x264AD00 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x264AD64 Offset: 0x264AD64 VA: 0x264AD64
	public void SetViewData(Action<int> subTabCallBack) { }

	// RVA: 0x264B0C0 Offset: 0x264B0C0 VA: 0x264B0C0
	private void OnSubTabItemClick(int day) { }

	// RVA: 0x264B2D0 Offset: 0x264B2D0 VA: 0x264B2D0
	public void SelectTabItemByIndex(int index) { }

	// RVA: 0x264B354 Offset: 0x264B354 VA: 0x264B354
	public void ScrollToSpecific(int curday) { }

	// RVA: 0x264B3E8 Offset: 0x264B3E8 VA: 0x264B3E8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x264B458 Offset: 0x264B458 VA: 0x264B458 Slot: 58
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x264B538 Offset: 0x264B538 VA: 0x264B538
	public void .ctor() { }

	// RVA: 0x264B5F0 Offset: 0x264B5F0 VA: 0x264B5F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x264B5F8 Offset: 0x264B5F8 VA: 0x264B5F8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x264B600 Offset: 0x264B600 VA: 0x264B600
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x264B608 Offset: 0x264B608 VA: 0x264B608
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass8_0 // TypeDefIndex: 18126
{

	// Fields
	public int day; // 0x10
	public UINewPlayerV3SubTabMainController <>4__this; // 0x18

	// Methods

	// RVA: 0x264B0B8 Offset: 0x264B0B8 VA: 0x264B0B8
	public void .ctor() { }

	// RVA: 0x264B610 Offset: 0x264B610 VA: 0x264B610
	internal void <SetViewData>b__0() { }
}
