// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCLogicEntityBridgingBase : IUGCLogicEntityBridging // TypeDefIndex: 32841
{

	// Fields
	protected SceneEditObjectBase m_EditObj; // 0x10
	protected UGCLogicEntity m_UGCLogicEntity; // 0x18

	// Properties
	public virtual SceneEditObjectBase EditObj { get; }

	// Methods

	// RVA: 0x576395C Offset: 0x576395C VA: 0x576395C Slot: 11
	public virtual SceneEditObjectBase get_EditObj() { }

	// RVA: 0x5763BAC Offset: 0x5763BAC VA: 0x5763BAC Slot: 12
	public virtual bool Init(string entityID, SceneEditObjectBase editObj, long[] componentIDs) { }

	// RVA: 0x5763DFC Offset: 0x5763DFC VA: 0x5763DFC Slot: 13
	public virtual void AddCustomProp(long propID, UGCVarValueDataV2 value) { }

	// RVA: 0x5764008 Offset: 0x5764008 VA: 0x5764008 Slot: 14
	public virtual void RemoveCustomProp(long propID) { }

	// RVA: 0x5764160 Offset: 0x5764160 VA: 0x5764160 Slot: 15
	public virtual void Destroy() { }

	// RVA: 0x57642E8 Offset: 0x57642E8 VA: 0x57642E8 Slot: 16
	protected virtual void OnEntityDataChange(long propID, UGCSimpleValue value) { }

	// RVA: 0x5764384 Offset: 0x5764384 VA: 0x5764384 Slot: 17
	protected virtual void SetRepItem(long propID, UGCSimpleValue value, bool isManullyChanged = true) { }

	// RVA: 0x5764E44 Offset: 0x5764E44 VA: 0x5764E44 Slot: 18
	public virtual void ManuallyApplyPropToEditObj(long propID, bool isManullyChanged = true) { }

	// RVA: 0x5764FAC Offset: 0x5764FAC VA: 0x5764FAC Slot: 19
	public virtual void ManualApplyAllDataStorePropsToEditObj(bool isManullyChanged = true) { }

	// RVA: 0x5764C4C Offset: 0x5764C4C VA: 0x5764C4C
	private Transform GetTargetParentTransform(string parentEntityId) { }

	// RVA: 0x5763A70 Offset: 0x5763A70 VA: 0x5763A70
	private SceneEditObjectBase FindSceneEditObjectByEntityId(string entityId) { }

	// RVA: 0x57652A0 Offset: 0x57652A0 VA: 0x57652A0
	public void .ctor() { }
}
