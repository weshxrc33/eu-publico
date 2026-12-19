// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCGoldenAgeFilterStyleRepItem // TypeDefIndex: 13984
{

	// Fields
	public const int PROP_ID_INTENSITY = -485000;
	public const int PROP_ID_WARMTH = -485001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnIntensityChangeEvent; // 0x18
	public Action<float> OnWarmthChangeEvent; // 0x20
	[CompilerGenerated]
	private float <Intensity>k__BackingField; // 0x28
	[CompilerGenerated]
	private float <Warmth>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public float Intensity { get; set; }
	public float Warmth { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCF9E0 Offset: 0x6FCF9E0 VA: 0x6FCF9E0
	public float get_Intensity() { }

	[CompilerGenerated]
	// RVA: 0x6FCF9E8 Offset: 0x6FCF9E8 VA: 0x6FCF9E8
	private void set_Intensity(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCF9F0 Offset: 0x6FCF9F0 VA: 0x6FCF9F0
	public float get_Warmth() { }

	[CompilerGenerated]
	// RVA: 0x6FCF9F8 Offset: 0x6FCF9F8 VA: 0x6FCF9F8
	private void set_Warmth(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FCFA00 Offset: 0x6FCFA00 VA: 0x6FCFA00
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCFA08 Offset: 0x6FCFA08 VA: 0x6FCFA08
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCFA10 Offset: 0x6FCFA10 VA: 0x6FCFA10
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCFBA0 Offset: 0x6FCFBA0 VA: 0x6FCFBA0
	public void OnDestroy() { }

	// RVA: 0x6FCFCA8 Offset: 0x6FCFCA8 VA: 0x6FCFCA8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
