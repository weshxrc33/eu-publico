// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBooyahPassSeasonPopoverController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19894
{

	// Fields
	private UIBooyahPassSeasonPopoverView m_View; // 0xF0
	private const string BOOYAHPASS_POPOVER_LOG = "BooyahPassPopover";
	private UIModelBooyahPass m_ModelBooyahPass; // 0xF8
	private Action m_OnClosed; // 0x100

	// Methods

	// RVA: 0x2E13CC4 Offset: 0x2E13CC4 VA: 0x2E13CC4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E13D70 Offset: 0x2E13D70 VA: 0x2E13D70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E1428C Offset: 0x2E1428C VA: 0x2E1428C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2E142F0 Offset: 0x2E142F0 VA: 0x2E142F0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2E14388 Offset: 0x2E14388 VA: 0x2E14388 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E143EC Offset: 0x2E143EC VA: 0x2E143EC Slot: 65
	public override void BeforeForceClose() { }

	// RVA: 0x2E14460 Offset: 0x2E14460 VA: 0x2E14460
	public void SetOnClosed(Action onClosed) { }

	// RVA: 0x2E140BC Offset: 0x2E140BC VA: 0x2E140BC
	public void SetViewData() { }

	// RVA: 0x2E144D0 Offset: 0x2E144D0 VA: 0x2E144D0
	private void OnGotoBpBtnClick() { }

	// RVA: 0x2E14648 Offset: 0x2E14648 VA: 0x2E14648
	private void OnContinueBtnClick() { }

	// RVA: 0x2E146AC Offset: 0x2E146AC VA: 0x2E146AC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E14778 Offset: 0x2E14778 VA: 0x2E14778 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E14804 Offset: 0x2E14804 VA: 0x2E14804
	public void .ctor() { }

	// RVA: 0x2E1480C Offset: 0x2E1480C VA: 0x2E1480C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E14814 Offset: 0x2E14814 VA: 0x2E14814
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2E1481C Offset: 0x2E1481C VA: 0x2E1481C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2E14824 Offset: 0x2E14824 VA: 0x2E14824
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2E1482C Offset: 0x2E1482C VA: 0x2E1482C
	public void <>iFixBaseProxy_BeforeForceClose() { }
}
