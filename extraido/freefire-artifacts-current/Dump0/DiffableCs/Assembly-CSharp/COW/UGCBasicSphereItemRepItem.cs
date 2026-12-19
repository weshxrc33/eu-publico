// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBasicSphereItemRepItem // TypeDefIndex: 13934
{

	// Fields
	public const int PROP_ID_RADIUS = -179000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnRadiusChangeEvent; // 0x18
	[CompilerGenerated]
	private float <Radius>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public float Radius { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAE234 Offset: 0x6EAE234 VA: 0x6EAE234
	public float get_Radius() { }

	[CompilerGenerated]
	// RVA: 0x6EAE23C Offset: 0x6EAE23C VA: 0x6EAE23C
	private void set_Radius(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAE244 Offset: 0x6EAE244 VA: 0x6EAE244
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAE24C Offset: 0x6EAE24C VA: 0x6EAE24C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAE254 Offset: 0x6EAE254 VA: 0x6EAE254
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EAE3B4 Offset: 0x6EAE3B4 VA: 0x6EAE3B4
	public void OnDestroy() { }

	// RVA: 0x6EAE4AC Offset: 0x6EAE4AC VA: 0x6EAE4AC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
