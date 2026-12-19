// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/CoinGenerator", fileName = "CoinGeneratorEditAttributeConfig")]
public class CoinGeneratorEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 14172
{

	// Fields
	[Header("<---- Gold Config---->")]
	public string CoinGeneratorKey; // 0x18
	public int CoinCountMaxValue; // 0x20
	public int CoinCountMinValue; // 0x24
	public int CoinDefaultValue; // 0x28
	public int CoinChangeStep; // 0x2C
	private EditorEntityData m_Datas; // 0x30

	// Methods

	// RVA: 0x77B6AFC Offset: 0x77B6AFC VA: 0x77B6AFC
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectCoinGenerator sceneEditAttribute) { }

	// RVA: 0x77B6D64 Offset: 0x77B6D64 VA: 0x77B6D64 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x77B6DC0 Offset: 0x77B6DC0 VA: 0x77B6DC0 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x77B6EC4 Offset: 0x77B6EC4 VA: 0x77B6EC4 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x77B705C Offset: 0x77B705C VA: 0x77B705C
	private void SetAttributeData(SceneEditObjectCoinGenerator coinGenerator, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x77B7158 Offset: 0x77B7158 VA: 0x77B7158
	public void .ctor() { }

	// RVA: 0x77B7160 Offset: 0x77B7160 VA: 0x77B7160
	public List<ItemEditAttributeUIData> <>iFixBaseProxy_GetDefaultUIData() { }

	// RVA: 0x77B7168 Offset: 0x77B7168 VA: 0x77B7168
	public List<ItemEditAttributeUIData> <>iFixBaseProxy_GetSceneEditObjectUIData(SceneEditObjectBase P0) { }

	// RVA: 0x77B7170 Offset: 0x77B7170 VA: 0x77B7170
	public void <>iFixBaseProxy_ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase P0, List<ItemEditAttributeCacheValueBase> P1) { }
}
