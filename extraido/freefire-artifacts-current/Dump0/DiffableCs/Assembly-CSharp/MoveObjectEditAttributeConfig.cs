// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/MoveObject", fileName = "MoveObjectEditAttributeConfig")]
[Serializable]
public class MoveObjectEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 392
{

	// Fields
	public string MoveTypeConfigTitleNameKey; // 0x18
	public int DefaultMoveMoveCSVCoinfigID; // 0x20
	[Header("ID in SceneEditMoveObjectMoveTemplate.csv---------------------")]
	public List<int> MoveCSVCoinfigIDList; // 0x28
	[Header("MoveType Name Key---------------------")]
	public List<string> MoveNameKey; // 0x30

	// Methods

	// RVA: 0x2ABC8DC Offset: 0x2ABC8DC VA: 0x2ABC8DC
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectMoveObject sceneEditObject) { }

	// RVA: 0x2ABCADC Offset: 0x2ABCADC VA: 0x2ABCADC
	public int GetDefaultValue(uint objId) { }

	// RVA: 0x2ABCC98 Offset: 0x2ABCC98 VA: 0x2ABCC98 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2ABCD60 Offset: 0x2ABCD60 VA: 0x2ABCD60 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2ABCD68 Offset: 0x2ABCD68 VA: 0x2ABCD68 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABCEC0 Offset: 0x2ABCEC0 VA: 0x2ABCEC0
	private void SetAttributeData(SceneEditObjectMoveObject moveObj, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABCF7C Offset: 0x2ABCF7C VA: 0x2ABCF7C
	public void .ctor() { }
}
