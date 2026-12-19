// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/BigToyBall", fileName = "BigToyBallEditAttributeConfig")]
public class BigToyBallAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 373
{

	// Fields
	[Header("VelocityXZ--------------------------")]
	public string VelocityXZConfigTitleNameKey; // 0x18
	public float VelocityXZ; // 0x20
	public float VelocityXZMin; // 0x24
	public float VelocityXZMax; // 0x28
	public float VelocityXZStep; // 0x2C
	[Header("VelocityY--------------------------")]
	public string VelocityYConfigTitleNameKey; // 0x30
	public float VelocityY; // 0x38
	public float VelocityYMin; // 0x3C
	public float VelocityYMax; // 0x40
	public float VelocityYStep; // 0x44

	// Methods

	// RVA: 0x2AB7798 Offset: 0x2AB7798 VA: 0x2AB7798
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectBigToyBall bigToyBall) { }

	// RVA: 0x2AB7AF0 Offset: 0x2AB7AF0 VA: 0x2AB7AF0 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2AB7AF8 Offset: 0x2AB7AF8 VA: 0x2AB7AF8 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2AB7BC0 Offset: 0x2AB7BC0 VA: 0x2AB7BC0 Slot: 6
	public override void ApplyDataCacheValueToObjectAttribute(SceneEditObjectBase sceneEditObject, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2AB7E44 Offset: 0x2AB7E44 VA: 0x2AB7E44 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2AB7D38 Offset: 0x2AB7D38 VA: 0x2AB7D38
	private void SetAttributeData(SceneEditObjectBigToyBall ballObject, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2AB7F9C Offset: 0x2AB7F9C VA: 0x2AB7F9C
	public void .ctor() { }
}
