// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/MiniSentry", fileName = "MiniSentryEditAttributeConfig")]
public class MiniSentryEditAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 390
{

	// Fields
	public string HPConfigTitleNameKey; // 0x18
	public uint HP; // 0x20
	public uint HPMin; // 0x24
	public uint HPMax; // 0x28
	public uint HPStep; // 0x2C
	public string AttackConfigTitleNameKey; // 0x30
	public uint Attack; // 0x38
	public uint AttackMin; // 0x3C
	public uint AttackMax; // 0x40
	public uint AttackStep; // 0x44
	public string DefenseConfigTitleNameKey; // 0x48
	public float Defense; // 0x50
	public float DefenseMin; // 0x54
	public float DefenseMax; // 0x58
	public float DefenseStep; // 0x5C
	public string AttackRangeConfigTitleNameKey; // 0x60
	public List<string> AttackRangeTitles; // 0x68
	public List<int> RangeList; // 0x70
	public string AttackIntervalConfigTitleNameKey; // 0x78
	public float AttackInterval; // 0x80
	public float AttackIntervalMin; // 0x84
	public float AttackIntervalMax; // 0x88
	public float AttackIntervalStep; // 0x8C
	public string TeamConfigTitleNameKey; // 0x90
	public string TeamLabelNeutralNameKey; // 0x98
	public string TeamTipKey; // 0xA0

	// Methods

	// RVA: 0x2ABAA74 Offset: 0x2ABAA74 VA: 0x2ABAA74
	public List<ItemEditAttributeUIData> GetUIData(SceneEditObjectMiniSentry miniSentryObj) { }

	// RVA: 0x2ABB810 Offset: 0x2ABB810 VA: 0x2ABB810 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2ABB818 Offset: 0x2ABB818 VA: 0x2ABB818 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2ABB8E0 Offset: 0x2ABB8E0 VA: 0x2ABB8E0 Slot: 6
	public override void ApplyDataCacheValueToObjectAttribute(SceneEditObjectBase sceneEditObject, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABBD1C Offset: 0x2ABBD1C VA: 0x2ABBD1C Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABBA58 Offset: 0x2ABBA58 VA: 0x2ABBA58
	private void SetAttributeData(SceneEditObjectMiniSentry sceneMiniSentry, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABBE74 Offset: 0x2ABBE74 VA: 0x2ABBE74
	public void .ctor() { }
}
