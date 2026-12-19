// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCGrapplingHookGunRepItem // TypeDefIndex: 13985
{

	// Fields
	public const int PROP_ID_THROWSPEED = -237000;
	public const int PROP_ID_TOWSPEED = -237001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnThrowSpeedChangeEvent; // 0x18
	public Action<float> OnTowSpeedChangeEvent; // 0x20
	[CompilerGenerated]
	private float <ThrowSpeed>k__BackingField; // 0x28
	[CompilerGenerated]
	private float <TowSpeed>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public float ThrowSpeed { get; set; }
	public float TowSpeed { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCFDF0 Offset: 0x6FCFDF0 VA: 0x6FCFDF0
	public float get_ThrowSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6FCFDF8 Offset: 0x6FCFDF8 VA: 0x6FCFDF8
	private void set_ThrowSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCFE00 Offset: 0x6FCFE00 VA: 0x6FCFE00
	public float get_TowSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6FCFE08 Offset: 0x6FCFE08 VA: 0x6FCFE08
	private void set_TowSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCFE10 Offset: 0x6FCFE10 VA: 0x6FCFE10
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCFE18 Offset: 0x6FCFE18 VA: 0x6FCFE18
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCFE20 Offset: 0x6FCFE20 VA: 0x6FCFE20
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCFFB0 Offset: 0x6FCFFB0 VA: 0x6FCFFB0
	public void OnDestroy() { }

	// RVA: 0x6FD00B8 Offset: 0x6FD00B8 VA: 0x6FD00B8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
