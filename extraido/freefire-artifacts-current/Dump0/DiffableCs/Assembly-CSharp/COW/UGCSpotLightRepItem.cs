// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSpotLightRepItem // TypeDefIndex: 14121
{

	// Fields
	public const int PROP_ID_INTENSITY = -426000;
	public const int PROP_ID_RANGE = -426001;
	public const int PROP_ID_SPOTANGLE = -426002;
	public const int PROP_ID_COLOR = -426003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnIntensityChangeEvent; // 0x18
	public Action<float> OnRangeChangeEvent; // 0x20
	public Action<float> OnSpotAngleChangeEvent; // 0x28
	public Action<int> OnColorChangeEvent; // 0x30
	[CompilerGenerated]
	private float <Intensity>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <Range>k__BackingField; // 0x3C
	[CompilerGenerated]
	private float <SpotAngle>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public float Intensity { get; set; }
	public float Range { get; set; }
	public float SpotAngle { get; set; }
	public int Color { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77A11F0 Offset: 0x77A11F0 VA: 0x77A11F0
	public float get_Intensity() { }

	[CompilerGenerated]
	// RVA: 0x77A11F8 Offset: 0x77A11F8 VA: 0x77A11F8
	private void set_Intensity(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A1200 Offset: 0x77A1200 VA: 0x77A1200
	public float get_Range() { }

	[CompilerGenerated]
	// RVA: 0x77A1208 Offset: 0x77A1208 VA: 0x77A1208
	private void set_Range(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A1210 Offset: 0x77A1210 VA: 0x77A1210
	public float get_SpotAngle() { }

	[CompilerGenerated]
	// RVA: 0x77A1218 Offset: 0x77A1218 VA: 0x77A1218
	private void set_SpotAngle(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A1220 Offset: 0x77A1220 VA: 0x77A1220
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x77A1228 Offset: 0x77A1228 VA: 0x77A1228
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x77A1230 Offset: 0x77A1230 VA: 0x77A1230
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A1238 Offset: 0x77A1238 VA: 0x77A1238
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A1240 Offset: 0x77A1240 VA: 0x77A1240
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A1418 Offset: 0x77A1418 VA: 0x77A1418
	public void OnDestroy() { }

	// RVA: 0x77A1540 Offset: 0x77A1540 VA: 0x77A1540
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
