// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/Wardrobe", fileName = "UGCWardrobeEditAttributeConfig")]
public class UGCWardrobeEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 14210
{

	// Fields
	[Header("<---- Clothes changer trigger range ---->")]
	public string TriggerRadiusKey; // 0x18
	public float TriggerRadiusMaxValue; // 0x20
	public float TriggerRadiusMinValue; // 0x24
	public float TriggerRadiusDefaultValue; // 0x28
	public float TriggerRadiusStep; // 0x2C
	[Header("<---- Whether to display the model ---->")]
	public string ModelShowKey; // 0x30
	public List<int> ModelShowList; // 0x38
	public List<string> ModelShowKeyList; // 0x40

	// Methods

	// RVA: 0x77C38CC Offset: 0x77C38CC VA: 0x77C38CC
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectWardrobe sceneEditObject) { }

	// RVA: 0x77C3CC8 Offset: 0x77C3CC8 VA: 0x77C3CC8 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x77C3D24 Offset: 0x77C3D24 VA: 0x77C3D24 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x77C3E28 Offset: 0x77C3E28 VA: 0x77C3E28 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x77C3FC0 Offset: 0x77C3FC0 VA: 0x77C3FC0
	private void SetAttributeData(SceneEditObjectWardrobe wardrobe, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x77C4128 Offset: 0x77C4128 VA: 0x77C4128
	public void .ctor() { }

	// RVA: 0x77C4130 Offset: 0x77C4130 VA: 0x77C4130
	public List<ItemEditAttributeUIData> <>iFixBaseProxy_GetDefaultUIData() { }

	// RVA: 0x77C4138 Offset: 0x77C4138 VA: 0x77C4138
	public List<ItemEditAttributeUIData> <>iFixBaseProxy_GetSceneEditObjectUIData(SceneEditObjectBase P0) { }

	// RVA: 0x77C4140 Offset: 0x77C4140 VA: 0x77C4140
	public void <>iFixBaseProxy_ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase P0, List<ItemEditAttributeCacheValueBase> P1) { }
}
