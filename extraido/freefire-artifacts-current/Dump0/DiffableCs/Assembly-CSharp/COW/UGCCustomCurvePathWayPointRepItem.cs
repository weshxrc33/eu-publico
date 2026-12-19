// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCustomCurvePathWayPointRepItem // TypeDefIndex: 13962
{

	// Fields
	public const int PROP_ID_ROLL = -432000;
	public const int PROP_ID_TANGENT = -432001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnRollChangeEvent; // 0x18
	public Action<Vector3> OnTangentChangeEvent; // 0x20
	[CompilerGenerated]
	private float <Roll>k__BackingField; // 0x28
	[CompilerGenerated]
	private Vector3 <Tangent>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public float Roll { get; set; }
	public Vector3 Tangent { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC6AE0 Offset: 0x6FC6AE0 VA: 0x6FC6AE0
	public float get_Roll() { }

	[CompilerGenerated]
	// RVA: 0x6FC6AE8 Offset: 0x6FC6AE8 VA: 0x6FC6AE8
	private void set_Roll(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6AF0 Offset: 0x6FC6AF0 VA: 0x6FC6AF0
	public Vector3 get_Tangent() { }

	[CompilerGenerated]
	// RVA: 0x6FC6AFC Offset: 0x6FC6AFC VA: 0x6FC6AFC
	private void set_Tangent(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x6FC6B08 Offset: 0x6FC6B08 VA: 0x6FC6B08
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC6B10 Offset: 0x6FC6B10 VA: 0x6FC6B10
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC6B18 Offset: 0x6FC6B18 VA: 0x6FC6B18
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC6CAC Offset: 0x6FC6CAC VA: 0x6FC6CAC
	public void OnDestroy() { }

	// RVA: 0x6FC6DB4 Offset: 0x6FC6DB4 VA: 0x6FC6DB4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
