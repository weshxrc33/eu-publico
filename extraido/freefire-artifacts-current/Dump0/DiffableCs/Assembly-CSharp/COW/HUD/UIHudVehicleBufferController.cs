// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
public class UIHudVehicleBufferController : UIBaseController // TypeDefIndex: 32235
{

	// Fields
	private UIHudVehicleBufferView m_View; // 0xB0
	private float m_StartTime; // 0xB8
	private float m_CDTime; // 0xBC
	private uint vItemID; // 0xC0

	// Properties
	public uint VehicleItemID { get; }

	// Methods

	// RVA: 0x55A50C0 Offset: 0x55A50C0 VA: 0x55A50C0
	public uint get_VehicleItemID() { }

	// RVA: 0x55A5120 Offset: 0x55A5120 VA: 0x55A5120
	public static ResourceID GetResourceID() { }

	// RVA: 0x55A51CC Offset: 0x55A51CC VA: 0x55A51CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55A5414 Offset: 0x55A5414 VA: 0x55A5414
	public void ResetUIData(uint vehicleItemID) { }

	// RVA: 0x55A55F4 Offset: 0x55A55F4 VA: 0x55A55F4
	public float UpdateView() { }

	// RVA: 0x55A56CC Offset: 0x55A56CC VA: 0x55A56CC
	public void .ctor() { }

	// RVA: 0x55A5754 Offset: 0x55A5754 VA: 0x55A5754
	public void <>iFixBaseProxy_OnUIInit() { }
}
