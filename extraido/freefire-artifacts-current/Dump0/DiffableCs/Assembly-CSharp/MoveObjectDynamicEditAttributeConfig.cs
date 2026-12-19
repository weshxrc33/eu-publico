// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/Move Object Dynamic", fileName = "MoveObjectDynamicEditAttributeConfig")]
[Serializable]
public class MoveObjectDynamicEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 391
{

	// Fields
	public string MoveDynamicTypeConfigTitleNameKey; // 0x18
	public int DefaultMoveMoveCSVCoinfigID; // 0x20
	[Header("ID in SceneEditMoveObjectMoveTemplate.csv---------------------")]
	public List<int> MoveCSVCoinfigIDList; // 0x28
	[Header("MoveType Name Key---------------------")]
	public List<string> MoveNameKey; // 0x30
	[Header("MoveValue Name Key-----------------------")]
	public string MoveDynamicValueConfigTitleNameKey; // 0x38
	public int MoveMinValue; // 0x40
	public int MoveMaxValue; // 0x44
	public int MoveDefaultValue; // 0x48
	public int MoveStepValue; // 0x4C

	// Methods

	// RVA: 0x2ABBE7C Offset: 0x2ABBE7C VA: 0x2ABBE7C
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectMoveObject sceneEditObject) { }

	// RVA: 0x2ABC2D8 Offset: 0x2ABC2D8 VA: 0x2ABC2D8
	private bool CheckExistConfigId(int configId) { }

	// RVA: 0x2ABC380 Offset: 0x2ABC380 VA: 0x2ABC380 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2ABC448 Offset: 0x2ABC448 VA: 0x2ABC448 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2ABC450 Offset: 0x2ABC450 VA: 0x2ABC450 Slot: 6
	public override void ApplyDataCacheValueToObjectAttribute(SceneEditObjectBase sceneEditObject, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABC69C Offset: 0x2ABC69C VA: 0x2ABC69C Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABC5D0 Offset: 0x2ABC5D0 VA: 0x2ABC5D0
	private void SetAttributeData(SceneEditObjectMoveObject moveObj, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABC7F4 Offset: 0x2ABC7F4 VA: 0x2ABC7F4
	public void .ctor() { }
}
