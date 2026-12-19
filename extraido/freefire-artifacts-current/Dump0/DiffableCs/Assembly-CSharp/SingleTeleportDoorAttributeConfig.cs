// Dll : Assembly-CSharp.dll
// Namespace: 
[CreateAssetMenu(menuName = "UGC/ItemAttributeConfig/Single Teleport Door", fileName = "SingleTeleportDoorAttributeConfig")]
[Serializable]
public class SingleTeleportDoorAttributeConfig : ItemEditAttributeBaseConfig // TypeDefIndex: 395
{

	// Fields
	public string TeleportOnOffTitleNameKey; // 0x18
	public int DefaultTeleportOnOff; // 0x20
	[Header("teleport value 0:Off 1:On ---------------------")]
	public List<string> TeleportOnOffTypeNameKey; // 0x28
	[Header("teleport value 0:Off 1:On ---------------------")]
	public List<int> TeleportOnOffValue; // 0x30
	public string ConfigTitleNameKey; // 0x38
	[Header("teleport type 0:Manually 1:Automatic")]
	public int DefaultTeleportType; // 0x40
	[Header("teleport name key ---------------------")]
	public List<string> TeleportTypeNameKey; // 0x48
	[Header("teleport value 0:Manually 1:Automatic ---------------------")]
	public List<int> TeleportTypeValue; // 0x50

	// Methods

	// RVA: 0x2ABDDF8 Offset: 0x2ABDDF8 VA: 0x2ABDDF8
	public List<ItemEditAttributeUIData> GetUIData(SceneEditSingleTeleport sceneEditObject) { }

	// RVA: 0x2ABE0B4 Offset: 0x2ABE0B4 VA: 0x2ABE0B4 Slot: 5
	public override List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2ABE17C Offset: 0x2ABE17C VA: 0x2ABE17C Slot: 4
	public override List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2ABE184 Offset: 0x2ABE184 VA: 0x2ABE184 Slot: 6
	public override void ApplyDataCacheValueToObjectAttribute(SceneEditObjectBase sceneEditObject, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABE40C Offset: 0x2ABE40C VA: 0x2ABE40C Slot: 7
	public override void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABE304 Offset: 0x2ABE304 VA: 0x2ABE304
	private void SetAttributeData(SceneEditObjectSingleTeleport moveObj, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABE564 Offset: 0x2ABE564 VA: 0x2ABE564
	public void .ctor() { }
}
