// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCSphereTriggerRepItem // TypeDefIndex: 14120
{

	// Fields
	public const int PROP_ID_RADIUS = -280000;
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
	// RVA: 0x77A0E74 Offset: 0x77A0E74 VA: 0x77A0E74
	public float get_Radius() { }

	[CompilerGenerated]
	// RVA: 0x77A0E7C Offset: 0x77A0E7C VA: 0x77A0E7C
	private void set_Radius(float value) { }

	[CompilerGenerated]
	// RVA: 0x77A0E84 Offset: 0x77A0E84 VA: 0x77A0E84
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77A0E8C Offset: 0x77A0E8C VA: 0x77A0E8C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77A0E94 Offset: 0x77A0E94 VA: 0x77A0E94
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77A0FF4 Offset: 0x77A0FF4 VA: 0x77A0FF4
	public void OnDestroy() { }

	// RVA: 0x77A10EC Offset: 0x77A10EC VA: 0x77A10EC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
