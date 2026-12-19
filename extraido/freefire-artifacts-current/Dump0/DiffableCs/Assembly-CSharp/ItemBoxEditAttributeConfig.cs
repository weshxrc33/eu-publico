// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/ItemBox", fileName = "ItemBoxEditAttributeConfig")]
public class ItemBoxEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 380
{

	// Fields
	[Header("ItemBoxDropList.csv  --------------------------")]
	public string TitleNameKey; // 0x18
	public List<int> DropIDList; // 0x20
	public List<string> DropIDTxtKeyList; // 0x28

	// Methods

	// RVA: 0x2AB9548 Offset: 0x2AB9548 VA: 0x2AB9548
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectItemBox sceneEditObject) { }

	// RVA: 0x2AB9DF0 Offset: 0x2AB9DF0 VA: 0x2AB9DF0 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2AB9DF8 Offset: 0x2AB9DF8 VA: 0x2AB9DF8 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2AB9EC0 Offset: 0x2AB9EC0 VA: 0x2AB9EC0 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABA018 Offset: 0x2ABA018 VA: 0x2ABA018
	private void SetAttributeData(SceneEditObjectItemBox itemBox, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABA124 Offset: 0x2ABA124 VA: 0x2ABA124
	public void .ctor() { }
}
