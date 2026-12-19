// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
[AddComponentMenu("")]
public class UIHudMapLegendItemController : UIBaseController // TypeDefIndex: 32746
{

	// Fields
	private UIHudMapLegendItemView m_View; // 0xB0
	public NJDGAIBMOJF Data; // 0xB8
	public bool IsToggled; // 0xC0
	private string m_DataKey; // 0xC8
	private VisualInstanceHolder m_ExtraHolder; // 0xD0

	// Methods

	// RVA: 0x56FD034 Offset: 0x56FD034 VA: 0x56FD034
	public static ResourceID GetResourceID() { }

	// RVA: 0x56FD0E0 Offset: 0x56FD0E0 VA: 0x56FD0E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x56FD3BC Offset: 0x56FD3BC VA: 0x56FD3BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x56FD444 Offset: 0x56FD444 VA: 0x56FD444
	public void SetData(string dataId, bool enableLine) { }

	// RVA: 0x56FD320 Offset: 0x56FD320 VA: 0x56FD320
	public void SetToggleState(bool value) { }

	// RVA: 0x56FDC50 Offset: 0x56FDC50 VA: 0x56FDC50
	private void UpdateRelatedModulesStateOnToggleClick(bool check) { }

	// RVA: 0x56FDDD8 Offset: 0x56FDDD8 VA: 0x56FDDD8
	private void DispatchEventsOnToggleValueChanged(bool selected) { }

	// RVA: 0x56FDF24 Offset: 0x56FDF24 VA: 0x56FDF24
	private void OnToggleClick() { }

	// RVA: 0x56FE100 Offset: 0x56FE100 VA: 0x56FE100
	public void .ctor() { }

	// RVA: 0x56FE198 Offset: 0x56FE198 VA: 0x56FE198
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x56FE1A0 Offset: 0x56FE1A0 VA: 0x56FE1A0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
