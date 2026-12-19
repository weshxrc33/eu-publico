// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCombineWeaponController : UIHudButtonBaseController // TypeDefIndex: 21237
{

	// Fields
	private UIHudCombineWeaponView m_View; // 0xB8
	private bool m_CanCombine; // 0xC0
	private bool m_ObserverOnVehicle; // 0xC1

	// Properties
	private bool HideCombineWeaponCtrl { get; }

	// Methods

	// RVA: 0x34782EC Offset: 0x34782EC VA: 0x34782EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3478398 Offset: 0x3478398 VA: 0x3478398
	private bool get_HideCombineWeaponCtrl() { }

	// RVA: 0x3478418 Offset: 0x3478418 VA: 0x3478418 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3478AFC Offset: 0x3478AFC VA: 0x3478AFC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34789C4 Offset: 0x34789C4 VA: 0x34789C4
	private void InitIsNewUI() { }

	// RVA: 0x3478EF8 Offset: 0x3478EF8 VA: 0x3478EF8
	private void DebugCombineBtnWrongVisibility() { }

	// RVA: 0x3478F54 Offset: 0x3478F54 VA: 0x3478F54
	private void OnCanCombineChanged(bool flag, bool flag1) { }

	// RVA: 0x3479260 Offset: 0x3479260 VA: 0x3479260
	private void OnSightingStateChanged(UiSightingStateChangedContext ctx) { }

	// RVA: 0x3479744 Offset: 0x3479744 VA: 0x3479744
	private void OnCombineStatusChanged(bool isCombine) { }

	// RVA: 0x3479478 Offset: 0x3479478 VA: 0x3479478
	private void FreshCombineStatus(bool isCombine) { }

	// RVA: 0x34797B0 Offset: 0x34797B0 VA: 0x34797B0 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x3479660 Offset: 0x3479660 VA: 0x3479660
	private void RefreshCtrlVisibility() { }

	// RVA: 0x3479838 Offset: 0x3479838 VA: 0x3479838
	private void OnObserverGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x3479944 Offset: 0x3479944 VA: 0x3479944
	private void OnObserverGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	// RVA: 0x3479A4C Offset: 0x3479A4C VA: 0x3479A4C
	private void OnLocalPlayerRevive() { }

	// RVA: 0x3479AB0 Offset: 0x3479AB0 VA: 0x3479AB0 Slot: 56
	protected override void OnBtnDown() { }

	// RVA: 0x3479BA8 Offset: 0x3479BA8 VA: 0x3479BA8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3479C84 Offset: 0x3479C84 VA: 0x3479C84
	public void .ctor() { }

	// RVA: 0x3479C8C Offset: 0x3479C8C VA: 0x3479C8C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3479C94 Offset: 0x3479C94 VA: 0x3479C94
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3479C9C Offset: 0x3479C9C VA: 0x3479C9C
	public void <>iFixBaseProxy_OnBtnDown() { }

	// RVA: 0x3479CA4 Offset: 0x3479CA4 VA: 0x3479CA4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
