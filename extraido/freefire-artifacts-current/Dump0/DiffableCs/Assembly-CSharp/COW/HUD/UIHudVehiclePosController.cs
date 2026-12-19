// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudVehiclePosController : UIHudVehiclePosControllerBase // TypeDefIndex: 32243
{

	// Fields
	private UIHudVehiclePosView m_View; // 0x140

	// Methods

	// RVA: 0x55AA284 Offset: 0x55AA284 VA: 0x55AA284
	public static ResourceID GetResourceID() { }

	// RVA: 0x55AA330 Offset: 0x55AA330 VA: 0x55AA330 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55AA5B0 Offset: 0x55AA5B0 VA: 0x55AA5B0 Slot: 57
	protected override void OnRegisterEvents() { }

	// RVA: 0x55AA79C Offset: 0x55AA79C VA: 0x55AA79C Slot: 58
	protected override void OnUnRegisterEvents() { }

	// RVA: 0x55AA988 Offset: 0x55AA988 VA: 0x55AA988
	private void OnPlayerGetOnVehicle(PlayerGetOnVehicleContext ctx) { }

	// RVA: 0x55AACC0 Offset: 0x55AACC0 VA: 0x55AACC0
	private void OnPlayerGetOffVehicle(PlayerGetOffVehicleContext ctx) { }

	[IDTag(1)]
	// RVA: 0x55AAD34 Offset: 0x55AAD34 VA: 0x55AAD34 Slot: 64
	protected override void CheckBindingForPlayerChange(Object player) { }

	[IDTag(0)]
	// RVA: 0x55AA9FC Offset: 0x55AA9FC VA: 0x55AA9FC
	private void CheckBindingForPlayerChange(Player changedPlayer, bool getOn = false) { }

	// RVA: 0x55AAE20 Offset: 0x55AAE20 VA: 0x55AAE20 Slot: 61
	public override void RecycleUI() { }

	// RVA: 0x55AAF68 Offset: 0x55AAF68 VA: 0x55AAF68
	public void .ctor() { }

	// RVA: 0x55AB000 Offset: 0x55AB000 VA: 0x55AB000
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x55AB004 Offset: 0x55AB004 VA: 0x55AB004
	public void <>iFixBaseProxy_OnRegisterEvents() { }

	// RVA: 0x55AB008 Offset: 0x55AB008 VA: 0x55AB008
	public void <>iFixBaseProxy_OnUnRegisterEvents() { }

	// RVA: 0x55AB00C Offset: 0x55AB00C VA: 0x55AB00C
	public void <>iFixBaseProxy_CheckBindingForPlayerChange(Object P0) { }

	// RVA: 0x55AB070 Offset: 0x55AB070 VA: 0x55AB070
	public void <>iFixBaseProxy_RecycleUI() { }
}
