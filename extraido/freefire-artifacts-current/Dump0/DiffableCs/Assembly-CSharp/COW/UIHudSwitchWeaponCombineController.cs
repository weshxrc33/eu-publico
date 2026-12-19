// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSwitchWeaponCombineController : UIHudButtonBaseController // TypeDefIndex: 22105
{

	// Fields
	private UIHudSwitchWeaponView m_View; // 0xB8
	private bool m_CanCombine; // 0xC0
	private bool m_ObserverOnVehicle; // 0xC1

	// Properties
	private bool HideCombineWeaponCtrl { get; }

	// Methods

	// RVA: 0x39296B0 Offset: 0x39296B0 VA: 0x39296B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x392975C Offset: 0x392975C VA: 0x392975C
	private bool get_HideCombineWeaponCtrl() { }

	// RVA: 0x39297DC Offset: 0x39297DC VA: 0x39297DC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3929D9C Offset: 0x3929D9C VA: 0x3929D9C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x392A198 Offset: 0x392A198 VA: 0x392A198
	private void DebugCombineBtnWrongVisibility() { }

	// RVA: 0x392A1F4 Offset: 0x392A1F4 VA: 0x392A1F4
	private void OnCanCombineChanged(bool flag, bool flag1) { }

	// RVA: 0x392A478 Offset: 0x392A478 VA: 0x392A478
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x392A88C Offset: 0x392A88C VA: 0x392A88C
	private void OnCombineStatusChanged(bool isCombine) { }

	// RVA: 0x392A690 Offset: 0x392A690 VA: 0x392A690
	private void FreshCombineStatus(bool isCombine) { }

	// RVA: 0x392A8F8 Offset: 0x392A8F8 VA: 0x392A8F8 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x392A7A8 Offset: 0x392A7A8 VA: 0x392A7A8
	private void RefreshCtrlVisibility() { }

	// RVA: 0x392A980 Offset: 0x392A980 VA: 0x392A980
	private void OnObserverGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x392AA8C Offset: 0x392AA8C VA: 0x392AA8C
	private void OnObserverGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x392AB94 Offset: 0x392AB94 VA: 0x392AB94
	private void OnLocalPlayerRevive() { }

	// RVA: 0x392ABF8 Offset: 0x392ABF8 VA: 0x392ABF8
	public void .ctor() { }

	// RVA: 0x392AC00 Offset: 0x392AC00 VA: 0x392AC00
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x392AC08 Offset: 0x392AC08 VA: 0x392AC08
	public void <>iFixBaseProxy_OnUIDestory() { }
}
