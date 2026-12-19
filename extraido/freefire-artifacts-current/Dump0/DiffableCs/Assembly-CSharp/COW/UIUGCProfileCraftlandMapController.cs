// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIUGCProfileCraftlandMapController : UIBaseController // TypeDefIndex: 23754
{

	// Fields
	private UIUGCProfileCraftlandMapView m_View; // 0xB0
	private UIUGCUnifiedMapSlot1Controller m_Item; // 0xB8
	protected SceneEditSlotInfo m_SlotInfo; // 0xC0
	protected List<string> m_PinModeMapShareCodeList; // 0xC8
	private bool m_IgnoreToggleChange; // 0xD0
	public Action OnToggleChangeCallback; // 0xD8

	// Methods

	// RVA: 0x40EDCE4 Offset: 0x40EDCE4 VA: 0x40EDCE4
	public static ResourceID GetResourceID() { }

	// RVA: 0x40EDD90 Offset: 0x40EDD90 VA: 0x40EDD90 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40EE0D4 Offset: 0x40EE0D4 VA: 0x40EE0D4
	private void OnToggleChange() { }

	// RVA: 0x40EE564 Offset: 0x40EE564 VA: 0x40EE564 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x40EE4BC Offset: 0x40EE4BC VA: 0x40EE4BC
	public string GetMapShareCode() { }

	// RVA: 0x40EE5C8 Offset: 0x40EE5C8 VA: 0x40EE5C8
	public void RefreshToggleState(bool value) { }

	// RVA: 0x40EE874 Offset: 0x40EE874 VA: 0x40EE874
	public void RefreshToggleIndex() { }

	// RVA: 0x40EE70C Offset: 0x40EE70C VA: 0x40EE70C
	private void SetToggleVisible(bool value, bool isToggleOn) { }

	// RVA: 0x40EEAB8 Offset: 0x40EEAB8 VA: 0x40EEAB8
	public void SetSlotInfo(SceneEditSlotInfo slotInfo, List<string> pinModeMapShareCodeList) { }

	// RVA: 0x40EEC00 Offset: 0x40EEC00 VA: 0x40EEC00
	public void SetFromInfo(UINavigationUtil.UINavigationFrom from, string fromInfo, EUGCScene scene) { }

	// RVA: 0x40EED30 Offset: 0x40EED30 VA: 0x40EED30
	public void .ctor() { }

	// RVA: 0x40EEDB8 Offset: 0x40EEDB8 VA: 0x40EEDB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x40EEDC0 Offset: 0x40EEDC0 VA: 0x40EEDC0
	public void <>iFixBaseProxy_OnUIOpen() { }
}
