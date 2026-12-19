// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/SpawnPoint", fileName = "SpawnPointAttributeConfig")]
public class SpawnBoxAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 396
{

	// Fields
	[Header("Spawn Box Count")]
	public string SpawnPointCountKey; // 0x18
	public int DefaultSpawnPointCount; // 0x20
	public int MinSpawnPointCount; // 0x24
	public int MaxSpawnPointCount; // 0x28
	[Header("Team ID")]
	public string TeamIDKey; // 0x30
	public int DefaultTeamID; // 0x38
	public List<string> TeamIndexLocKeys; // 0x40
	public List<string> TeamIndexStrs; // 0x48
	public List<int> TeamIndexs; // 0x50

	// Methods

	// RVA: 0x2ABE68C Offset: 0x2ABE68C VA: 0x2ABE68C
	private void OnEnable() { }

	// RVA: 0x2ABE938 Offset: 0x2ABE938 VA: 0x2ABE938 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2ABE9D0 Offset: 0x2ABE9D0 VA: 0x2ABE9D0
	private void AddCompSpawnCount(int count, List<ItemEditAttributeUIData> comps) { }

	// RVA: 0x2ABEB3C Offset: 0x2ABEB3C VA: 0x2ABEB3C
	private void AddCompTeamID(int team, List<ItemEditAttributeUIData> comps) { }

	// RVA: 0x2ABECC0 Offset: 0x2ABECC0 VA: 0x2ABECC0 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2ABEE14 Offset: 0x2ABEE14 VA: 0x2ABEE14
	private int ParseSpawnCount(List<ItemEditAttributeCacheValueBase> vals) { }

	// RVA: 0x2ABEEF0 Offset: 0x2ABEEF0 VA: 0x2ABEEF0
	private int ParseTeamID(List<ItemEditAttributeCacheValueBase> vals) { }

	// RVA: 0x2ABEFB4 Offset: 0x2ABEFB4 VA: 0x2ABEFB4 Slot: 6
	public override void ApplyDataCacheValueToObjectAttribute(SceneEditObjectBase obj, List<ItemEditAttributeCacheValueBase> vals) { }

	// RVA: 0x2ABF1F8 Offset: 0x2ABF1F8 VA: 0x2ABF1F8 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attr, List<ItemEditAttributeCacheValueBase> vals) { }

	// RVA: 0x2ABF490 Offset: 0x2ABF490 VA: 0x2ABF490
	public void .ctor() { }
}
