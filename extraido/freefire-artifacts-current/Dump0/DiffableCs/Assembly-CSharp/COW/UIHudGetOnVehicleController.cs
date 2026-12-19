// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal abstract class UIHudGetOnVehicleController : UIHudButtonBaseController // TypeDefIndex: 21424
{

	// Fields
	private bool hudStatsCached; // 0xB8

	// Methods

	// RVA: 0x357E6BC Offset: 0x357E6BC VA: 0x357E6BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x357E898 Offset: 0x357E898 VA: 0x357E898 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x357EA5C Offset: 0x357EA5C VA: 0x357EA5C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x357EBB4 Offset: 0x357EBB4 VA: 0x357EBB4 Slot: 60
	public virtual void OnActionEnter(VehicleTriggerEnterContext ctx) { }

	// RVA: 0x357ED40 Offset: 0x357ED40 VA: 0x357ED40 Slot: 61
	protected virtual bool ShouldShow(bool driverEmpty, bool passengerEmpty) { }

	// RVA: 0x357EDB4 Offset: 0x357EDB4 VA: 0x357EDB4
	protected void OnActionEnd() { }

	// RVA: 0x357EE28 Offset: 0x357EE28 VA: 0x357EE28
	protected void .ctor() { }

	// RVA: 0x357EE30 Offset: 0x357EE30 VA: 0x357EE30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x357EE38 Offset: 0x357EE38 VA: 0x357EE38
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x357EE40 Offset: 0x357EE40 VA: 0x357EE40
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
