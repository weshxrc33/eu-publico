// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudVehicleAsMissileTargetControllerBase : UIHudVehiclePosControllerBase // TypeDefIndex: 32244
{

	// Fields
	protected List<LevelMissileBase> m_BindMissiles; // 0x140
	protected bool m_AimTarget; // 0x148

	// Methods

	// RVA: 0x55AB074 Offset: 0x55AB074 VA: 0x55AB074 Slot: 64
	protected override void CheckBindingForPlayerChange(Object player) { }

	// RVA: 0x55AB1E4 Offset: 0x55AB1E4 VA: 0x55AB1E4
	internal void BindMissile(LevelMissileBase m) { }

	// RVA: 0x55AB328 Offset: 0x55AB328 VA: 0x55AB328
	internal void UnBindMissile(LevelMissileBase m) { }

	// RVA: 0x55AB444 Offset: 0x55AB444 VA: 0x55AB444 Slot: 65
	internal virtual void SetAsAimTarget(bool b, UiDriverAimingTargetChangeContext ctx) { }

	// RVA: 0x55AB520 Offset: 0x55AB520 VA: 0x55AB520 Slot: 61
	public override void RecycleUI() { }

	// RVA: 0x55AB654 Offset: 0x55AB654 VA: 0x55AB654
	public void .ctor() { }

	// RVA: 0x55AB74C Offset: 0x55AB74C VA: 0x55AB74C
	public void <>iFixBaseProxy_RecycleUI() { }

	// RVA: 0x55AB750 Offset: 0x55AB750 VA: 0x55AB750
	public void <>iFixBaseProxy_CheckBindingForPlayerChange(Object P0) { }
}
