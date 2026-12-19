// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBumperVehicleRepItem // TypeDefIndex: 13941
{

	// Fields
	public const int PROP_ID_GEARSHIFTINGDELAY = -221000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnGearShiftingDelayChangeEvent; // 0x18
	[CompilerGenerated]
	private float <GearShiftingDelay>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public float GearShiftingDelay { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAFC14 Offset: 0x6EAFC14 VA: 0x6EAFC14
	public float get_GearShiftingDelay() { }

	[CompilerGenerated]
	// RVA: 0x6EAFC1C Offset: 0x6EAFC1C VA: 0x6EAFC1C
	private void set_GearShiftingDelay(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAFC24 Offset: 0x6EAFC24 VA: 0x6EAFC24
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAFC2C Offset: 0x6EAFC2C VA: 0x6EAFC2C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAFC34 Offset: 0x6EAFC34 VA: 0x6EAFC34
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAFD94 Offset: 0x6EAFD94 VA: 0x6EAFD94
	public void OnDestroy() { }

	// RVA: 0x6EAFE8C Offset: 0x6EAFE8C VA: 0x6EAFE8C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
