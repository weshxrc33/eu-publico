// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCMeshRenderRepItem // TypeDefIndex: 14047
{

	// Fields
	public const int PROP_ID_MESHID = -185000;
	public const int PROP_ID_MATERIALS = -185001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnMeshIDChangeEvent; // 0x18
	public Action<List<object>> OnMaterialsChangeEvent; // 0x20
	[CompilerGenerated]
	private string <MeshID>k__BackingField; // 0x28
	[CompilerGenerated]
	private List<object> <Materials>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public string MeshID { get; set; }
	public List<object> Materials { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72557E4 Offset: 0x72557E4 VA: 0x72557E4
	public string get_MeshID() { }

	[CompilerGenerated]
	// RVA: 0x72557EC Offset: 0x72557EC VA: 0x72557EC
	private void set_MeshID(string value) { }

	[CompilerGenerated]
	// RVA: 0x72557F4 Offset: 0x72557F4 VA: 0x72557F4
	public List<object> get_Materials() { }

	[CompilerGenerated]
	// RVA: 0x72557FC Offset: 0x72557FC VA: 0x72557FC
	private void set_Materials(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x7255804 Offset: 0x7255804 VA: 0x7255804
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x725580C Offset: 0x725580C VA: 0x725580C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7255814 Offset: 0x7255814 VA: 0x7255814
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x72559D0 Offset: 0x72559D0 VA: 0x72559D0
	public void OnDestroy() { }

	// RVA: 0x7255AD8 Offset: 0x7255AD8 VA: 0x7255AD8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
