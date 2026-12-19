// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public abstract class UIHudVehiclePosControllerBase : UIHudEntityPosControllerBase // TypeDefIndex: 32242
{

	// Methods

	// RVA: 0x55A9780 Offset: 0x55A9780 VA: 0x55A9780 Slot: 57
	protected override void OnRegisterEvents() { }

	// RVA: 0x55A9A34 Offset: 0x55A9A34 VA: 0x55A9A34 Slot: 58
	protected override void OnUnRegisterEvents() { }

	// RVA: 0x55A9CE8 Offset: 0x55A9CE8 VA: 0x55A9CE8
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x55A9DF8 Offset: 0x55A9DF8 VA: 0x55A9DF8
	private void OnTargetPlayerChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x55A9E94 Offset: 0x55A9E94 VA: 0x55A9E94
	private void OnVehicleDead(Vehicle ctx) { }

	// RVA: 0x55A9F90 Offset: 0x55A9F90 VA: 0x55A9F90 Slot: 64
	protected virtual void CheckBindingForPlayerChange(Object player) { }

	// RVA: 0x55A9FF4 Offset: 0x55A9FF4 VA: 0x55A9FF4 Slot: 59
	public override void BindTarget(Entity e) { }

	// RVA: 0x55AA140 Offset: 0x55AA140 VA: 0x55AA140
	protected void .ctor() { }

	// RVA: 0x55AA1D8 Offset: 0x55AA1D8 VA: 0x55AA1D8
	public void <>iFixBaseProxy_BindTarget(Entity P0) { }

	// RVA: 0x55AA1DC Offset: 0x55AA1DC VA: 0x55AA1DC
	public void <>iFixBaseProxy_OnRegisterEvents() { }

	// RVA: 0x55AA230 Offset: 0x55AA230 VA: 0x55AA230
	public void <>iFixBaseProxy_OnUnRegisterEvents() { }
}
