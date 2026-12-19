// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/Buff", fileName = "BuffEditAttributeConfig")]
public class BuffEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 374
{

	// Fields
	[Header("BuffType--------------------------")]
	public string BuffTypeConfigTitleNameKey; // 0x18
	public List<uint> BuffTypeList; // 0x20
	public List<string> BuffTypeTxtKeyList; // 0x28
	[Header("BuffTimeConfig--------------------------")]
	public string BuffTimeConfigTitleNameKey; // 0x30
	public int BuffMinTime; // 0x38
	public int BuffMaxTime; // 0x3C
	public int BuffDefaultTime; // 0x40
	[Tooltip("the value of Once sub or add ")]
	public int BuffStepTime; // 0x44

	// Methods

	// RVA: 0x2AB7FC8 Offset: 0x2AB7FC8 VA: 0x2AB7FC8
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectBuff sceneEditObject) { }

	// RVA: 0x2AB8638 Offset: 0x2AB8638 VA: 0x2AB8638 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2AB8640 Offset: 0x2AB8640 VA: 0x2AB8640 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2AB8708 Offset: 0x2AB8708 VA: 0x2AB8708 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2AB8860 Offset: 0x2AB8860 VA: 0x2AB8860
	private void SetAttributeData(SceneEditObjectBuff sceneBuff, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2AB897C Offset: 0x2AB897C VA: 0x2AB897C
	public void .ctor() { }
}
