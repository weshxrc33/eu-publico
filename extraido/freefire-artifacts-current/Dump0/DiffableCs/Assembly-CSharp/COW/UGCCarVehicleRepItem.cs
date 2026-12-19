// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCarVehicleRepItem // TypeDefIndex: 13946
{

	// Fields
	public const int PROP_ID_GEARSHIFTINGDELAY = -222000;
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
	// RVA: 0x6EB1DAC Offset: 0x6EB1DAC VA: 0x6EB1DAC
	public float get_GearShiftingDelay() { }

	[CompilerGenerated]
	// RVA: 0x6EB1DB4 Offset: 0x6EB1DB4 VA: 0x6EB1DB4
	private void set_GearShiftingDelay(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB1DBC Offset: 0x6EB1DBC VA: 0x6EB1DBC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB1DC4 Offset: 0x6EB1DC4 VA: 0x6EB1DC4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB1DCC Offset: 0x6EB1DCC VA: 0x6EB1DCC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB1F2C Offset: 0x6EB1F2C VA: 0x6EB1F2C
	public void OnDestroy() { }

	// RVA: 0x6EB2024 Offset: 0x6EB2024 VA: 0x6EB2024
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
