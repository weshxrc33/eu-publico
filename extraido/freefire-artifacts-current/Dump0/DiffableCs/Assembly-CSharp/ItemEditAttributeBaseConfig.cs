// Dll : Assembly-CSharp.dll
// Namespace: 
public class ItemEditAttributeBaseConfig : ScriptableObject // TypeDefIndex: 381
{

	// Methods

	// RVA: 0x2AB9A18 Offset: 0x2AB9A18 VA: 0x2AB9A18
	public ItemEditAttributeUIDataHorizontalSelect GetResetPerRoundUIData(SceneEditObjectAttrBase sceneEditObject, bool isResetIfOldVersion = false) { }

	// RVA: 0x2ABA204 Offset: 0x2ABA204 VA: 0x2ABA204 Slot: 4
	public virtual List<ItemEditAttributeUIData> GetDefaultUIData() { }

	// RVA: 0x2ABA20C Offset: 0x2ABA20C VA: 0x2ABA20C Slot: 5
	public virtual List<ItemEditAttributeUIData> GetSceneEditObjectUIData(SceneEditObjectBase sceneEditObject) { }

	// RVA: 0x2ABA214 Offset: 0x2ABA214 VA: 0x2ABA214 Slot: 6
	public virtual void ApplyDataCacheValueToObjectAttribute(SceneEditObjectBase sceneEditObject, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2ABA218 Offset: 0x2ABA218 VA: 0x2ABA218 Slot: 7
	public virtual void ApplyChangedDataValueToObjectAttribute(SceneEditObjectAttrBase attrBase, List<ItemEditAttributeCacheValueBase> uiDataList) { }

	// RVA: 0x2AB7FC0 Offset: 0x2AB7FC0 VA: 0x2AB7FC0
	public void .ctor() { }
}
