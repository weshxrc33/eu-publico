// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTimelinePreviewBaseEntity : IUGCTimelinePreviewEntity // TypeDefIndex: 33163
{

	// Fields
	protected UGCRuntime m_UGCRuntime; // 0x10
	protected string m_EntityID; // 0x18
	protected UGCLogicEntity m_UGCLogicEntity; // 0x20
	protected OJHNAENLBIO m_EditorEntityData; // 0x28
	protected SceneEditObjectAttrBase m_ObjAttr; // 0x30
	protected SceneEditObjectBase m_EditObj; // 0x38
	protected Dictionary<long, IUGCValue> m_PreviewInitRepItemMap; // 0x40
	protected bool m_Registered; // 0x48

	// Methods

	// RVA: 0x58A3308 Offset: 0x58A3308 VA: 0x58A3308 Slot: 7
	public virtual bool Init(UGCRuntime ugcRuntime, string entityID) { }

	// RVA: 0x58A391C Offset: 0x58A391C VA: 0x58A391C Slot: 8
	public virtual void Destroy() { }

	// RVA: 0x58A4644 Offset: 0x58A4644 VA: 0x58A4644 Slot: 9
	public virtual IUGCValue GetPreviewRepItemData(long propId) { }

	// RVA: 0x58A2B78 Offset: 0x58A2B78 VA: 0x58A2B78
	public void RestoreRepItemModify() { }

	// RVA: 0x58A43E8 Offset: 0x58A43E8 VA: 0x58A43E8
	public void RestoreRepItemModifyByPropID(long propID) { }

	// RVA: 0x58A46C8 Offset: 0x58A46C8 VA: 0x58A46C8 Slot: 10
	protected virtual void OnUGCEntityRepChange(long propId, UGCSimpleValue value) { }

	// RVA: 0x58A3C8C Offset: 0x58A3C8C VA: 0x58A3C8C
	public void .ctor() { }
}
