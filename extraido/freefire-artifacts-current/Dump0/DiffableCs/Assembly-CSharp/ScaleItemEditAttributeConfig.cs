// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/ScaleItem", fileName = "ScaleItemEditAttributeConfig")]
public class ScaleItemEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 394
{

	// Fields
	[Header("ScaleX--------------------------")]
	public string ScaleXConfigTitleNameKey; // 0x18
	public float ScaleXMinValue; // 0x20
	public float ScaleXMaxValue; // 0x24
	public float ScaleXDefaultValue; // 0x28
	public float ScaleXStepValue; // 0x2C
	[Header("ScaleY--------------------------")]
	public string ScaleYConfigTitleNameKey; // 0x30
	public float ScaleYMinValue; // 0x38
	public float ScaleYMaxValue; // 0x3C
	public float ScaleYDefaultValue; // 0x40
	public float ScaleYStepValue; // 0x44
	[Header("ScaleZ--------------------------")]
	public string ScaleZConfigTitleNameKey; // 0x48
	public float ScaleZMinValue; // 0x50
	public float ScaleZMaxValue; // 0x54
	public float ScaleZDefaultValue; // 0x58
	public float ScaleZStepValue; // 0x5C

	// Properties
	protected virtual int GetScaleUIDataBeginIndex { get; }

	// Methods

	// RVA: 0x2ABD45C Offset: 0x2ABD45C VA: 0x2ABD45C Slot: 8
	protected virtual int get_GetScaleUIDataBeginIndex() { }

	// RVA: 0x2ABD464 Offset: 0x2ABD464 VA: 0x2ABD464
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectScalableItem sceneEditObject) { }

	// RVA: 0x2ABD8BC Offset: 0x2ABD8BC VA: 0x2ABD8BC Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2ABD8C4 Offset: 0x2ABD8C4 VA: 0x2ABD8C4 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2ABD98C Offset: 0x2ABD98C VA: 0x2ABD98C Slot: 6
	public override void ApplyDataCacheValueToObjectAttribute(SceneEditObjectBase sceneEditObject, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABDC84 Offset: 0x2ABDC84 VA: 0x2ABDC84 Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABDAFC Offset: 0x2ABDAFC VA: 0x2ABDAFC
	protected void SetScaleAttributeData(SceneEditObjectScalableItem scalableItem, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABDDF0 Offset: 0x2ABDDF0 VA: 0x2ABDDF0
	public void .ctor() { }
}
