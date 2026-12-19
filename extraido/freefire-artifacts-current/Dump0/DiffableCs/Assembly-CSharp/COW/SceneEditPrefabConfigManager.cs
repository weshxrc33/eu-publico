// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SceneEditPrefabConfigManager : SingletonModule<SceneEditPrefabConfigManager> // TypeDefIndex: 11861
{

	// Fields
	private List<SceneEditPrefabConfigData> mPrefabConfigDataList; // 0x18
	private Dictionary<int, List<uint>> mInstanceGeneratorMap; // 0x20

	// Properties
	public List<SceneEditPrefabConfigData> PrefabConfigDataList { get; }

	// Methods

	// RVA: 0x500E02C Offset: 0x500E02C VA: 0x500E02C
	public List<SceneEditPrefabConfigData> get_PrefabConfigDataList() { }

	// RVA: 0x500E084 Offset: 0x500E084 VA: 0x500E084 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x500E184 Offset: 0x500E184 VA: 0x500E184
	public void Load() { }

	// RVA: 0x500E434 Offset: 0x500E434 VA: 0x500E434
	public void ReLoad() { }

	// RVA: 0x500E578 Offset: 0x500E578 VA: 0x500E578 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x500E5CC Offset: 0x500E5CC VA: 0x500E5CC
	public SceneEditPrefabConfigData GetPrefabConfigData(uint itemID, bool includeCustomLevelObject = true) { }

	// RVA: 0x500E7E4 Offset: 0x500E7E4 VA: 0x500E7E4
	public List<uint> GetPrefabConfigDataByUGCType(string ugcType, bool includeCustomLevelObject = true) { }

	// RVA: 0x500EA68 Offset: 0x500EA68 VA: 0x500EA68
	public void GetPrefabConfigDataByType(uint typeID, ref List<SceneEditPrefabConfigData> ret) { }

	[IDTag(0)]
	// RVA: 0x500EAD8 Offset: 0x500EAD8 VA: 0x500EAD8
	public SceneEditPrefabConfigData GetPrefabConfigDataByItemType(uint itemType) { }

	[IDTag(1)]
	// RVA: 0x500EBD8 Offset: 0x500EBD8 VA: 0x500EBD8
	public void GetPrefabConfigDataByItemType(uint itemType, ref List<SceneEditPrefabConfigData> ret) { }

	// RVA: 0x500EDB0 Offset: 0x500EDB0 VA: 0x500EDB0
	public string ItemTypeToUGCTypeName(uint itemType) { }

	// RVA: 0x500EED0 Offset: 0x500EED0 VA: 0x500EED0
	public List<SceneEditPrefabConfigData> GetAllItemDataForGroupID(int groupID) { }

	// RVA: 0x500F10C Offset: 0x500F10C VA: 0x500F10C
	public void .ctor() { }
}
