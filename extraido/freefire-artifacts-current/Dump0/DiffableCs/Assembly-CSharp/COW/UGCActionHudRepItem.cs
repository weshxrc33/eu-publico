// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCActionHudRepItem // TypeDefIndex: 13916
{

	// Fields
	public const int PROP_ID_OPENSTATE = -83000;
	public const int PROP_ID_ENTITYID = -83001;
	public const int PROP_ID_PARAMS = -83002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<string> OnEntityIDChangeEvent; // 0x20
	public Action<List<object>> OnParamsChangeEvent; // 0x28
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <EntityID>k__BackingField; // 0x38
	[CompilerGenerated]
	private List<object> <Params>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public bool OpenState { get; set; }
	public string EntityID { get; set; }
	public List<object> Params { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6DA1F44 Offset: 0x6DA1F44 VA: 0x6DA1F44
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6DA1F4C Offset: 0x6DA1F4C VA: 0x6DA1F4C
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6DA1F54 Offset: 0x6DA1F54 VA: 0x6DA1F54
	public string get_EntityID() { }

	[CompilerGenerated]
	// RVA: 0x6DA1F5C Offset: 0x6DA1F5C VA: 0x6DA1F5C
	private void set_EntityID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6DA1F64 Offset: 0x6DA1F64 VA: 0x6DA1F64
	public List<object> get_Params() { }

	[CompilerGenerated]
	// RVA: 0x6DA1F6C Offset: 0x6DA1F6C VA: 0x6DA1F6C
	private void set_Params(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x6DA1F74 Offset: 0x6DA1F74 VA: 0x6DA1F74
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6DA1F7C Offset: 0x6DA1F7C VA: 0x6DA1F7C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6DA1F84 Offset: 0x6DA1F84 VA: 0x6DA1F84
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6DA2164 Offset: 0x6DA2164 VA: 0x6DA2164
	public void OnDestroy() { }

	// RVA: 0x6DA227C Offset: 0x6DA227C VA: 0x6DA227C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
