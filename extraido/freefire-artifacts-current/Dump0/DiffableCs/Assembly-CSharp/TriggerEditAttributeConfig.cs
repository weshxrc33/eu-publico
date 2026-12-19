// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/Trigger", fileName = "TriggerEditAttributeConfig")]
public class TriggerEditAttributeConfig : ScaleItemEditAttributeConfig // TypeDefIndex: 397
{

	// Fields
	[Header("BeginTriggerConfig---------------------")]
	public string TriggerTypeTitleNameKey; // 0x60
	[Header("DefaultTriggerType---------------------")]
	public CEDEAJHGFKK DefaultTriggerType; // 0x68
	[Header("TriggerTypeList---------------------")]
	public List<uint> TriggerTypeList; // 0x70
	[Header("TriggerType Name Key---------------------")]
	public List<string> TriggerTypeNameKeyList; // 0x78
	[Header("TriggerIsShowTitleNameKey---------------------")]
	public string TriggerIsShowTitleNameKey; // 0x80
	[Header("ShowOrHideConfig (true:show false:hide) ---------------------")]
	public bool IsDefaultShow; // 0x88
	[Header("ShowOrHideConfig Name Key, first element is show, second is hide!!!!---------------------")]
	public List<string> TriggerShowConfigNameKeyList; // 0x90

	// Properties
	protected override int GetScaleUIDataBeginIndex { get; }

	// Methods

	// RVA: 0x2ABF498 Offset: 0x2ABF498 VA: 0x2ABF498 Slot: 8
	protected override int get_GetScaleUIDataBeginIndex() { }

	// RVA: 0x2ABF4A0 Offset: 0x2ABF4A0 VA: 0x2ABF4A0
	public List<ItemEditAttributeUIData> GetTriggerUIData(SceneEditObjectTrigger sceneEditObject) { }

	// RVA: 0x2ABFA94 Offset: 0x2ABFA94 VA: 0x2ABFA94 Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2ABFB10 Offset: 0x2ABFB10 VA: 0x2ABFB10 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2ABFC1C Offset: 0x2ABFC1C VA: 0x2ABFC1C Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABFD74 Offset: 0x2ABFD74 VA: 0x2ABFD74
	private void SetTriggerAttributeData(SceneEditObjectTrigger triggerObj, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABFE7C Offset: 0x2ABFE7C VA: 0x2ABFE7C
	public void .ctor() { }
}
