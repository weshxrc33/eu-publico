// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/Goal", fileName = "GoalAttributeConfig")]
public class GoalAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 376
{

	// Fields
	[Header("Team ID")]
	public string TeamIDKey; // 0x18
	public int DefaultTeamID; // 0x20
	public List<int> TeamIndexs; // 0x28
	public List<string> TeamIndexLocKeys; // 0x30
	public List<string> TeamIndexStrs; // 0x38

	// Methods

	// RVA: 0x2AB8A64 Offset: 0x2AB8A64 VA: 0x2AB8A64
	public void OnEnable() { }

	// RVA: 0x2AB8D10 Offset: 0x2AB8D10 VA: 0x2AB8D10 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2AB8D98 Offset: 0x2AB8D98 VA: 0x2AB8D98
	private void AddUIDataTeamID(int teamid, List<ItemEditAttributeUIData> uis) { }

	// RVA: 0x2AB90E0 Offset: 0x2AB90E0 VA: 0x2AB90E0 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase obj) { }

	// RVA: 0x2AB9218 Offset: 0x2AB9218 VA: 0x2AB9218 Slot: 6
	public override void ApplyDataCacheValueToObjectAttribute(SceneEditObjectBase obj, List<ItemEditAttributeCacheValueBase> vals) { }

	// RVA: 0x2AB937C Offset: 0x2AB937C VA: 0x2AB937C Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attr, List<ItemEditAttributeCacheValueBase> vals) { }

	// RVA: 0x2AB9540 Offset: 0x2AB9540 VA: 0x2AB9540
	public void .ctor() { }
}
