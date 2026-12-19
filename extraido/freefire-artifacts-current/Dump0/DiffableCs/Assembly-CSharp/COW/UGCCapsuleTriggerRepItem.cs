// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCapsuleTriggerRepItem // TypeDefIndex: 13944
{

	// Fields
	public const int PROP_ID_RADIUS = -281000;
	public const int PROP_ID_HEIGHT = -281001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnRadiusChangeEvent; // 0x18
	public Action<float> OnHeightChangeEvent; // 0x20
	[CompilerGenerated]
	private float <Radius>k__BackingField; // 0x28
	[CompilerGenerated]
	private float <Height>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public float Radius { get; set; }
	public float Height { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB1250 Offset: 0x6EB1250 VA: 0x6EB1250
	public float get_Radius() { }

	[CompilerGenerated]
	// RVA: 0x6EB1258 Offset: 0x6EB1258 VA: 0x6EB1258
	private void set_Radius(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB1260 Offset: 0x6EB1260 VA: 0x6EB1260
	public float get_Height() { }

	[CompilerGenerated]
	// RVA: 0x6EB1268 Offset: 0x6EB1268 VA: 0x6EB1268
	private void set_Height(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB1270 Offset: 0x6EB1270 VA: 0x6EB1270
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB1278 Offset: 0x6EB1278 VA: 0x6EB1278
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB1280 Offset: 0x6EB1280 VA: 0x6EB1280
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB1410 Offset: 0x6EB1410 VA: 0x6EB1410
	public void OnDestroy() { }

	// RVA: 0x6EB1518 Offset: 0x6EB1518 VA: 0x6EB1518
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
