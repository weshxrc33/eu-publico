// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UISceneEditItemAttributeControllerBase : UIBaseController // TypeDefIndex: 18526
{

	// Fields
	protected string m_LogicEntityID; // 0xB0
	protected long m_PropID; // 0xB8
	protected ItemEditAttributeUIData_V2 m_ModelData; // 0xC0

	// Methods

	// RVA: 0x27D8F04 Offset: 0x27D8F04 VA: 0x27D8F04 Slot: 56
	public virtual void InitShowData(ItemEditAttributeUIData_V2 data) { }

	// RVA: 0x27DDE78 Offset: 0x27DDE78 VA: 0x27DDE78
	protected void InitDataStoreInfo(ItemEditAttributeUIData_V2 data) { }

	[IDTag(2)]
	// RVA: 0x27DCA58 Offset: 0x27DCA58 VA: 0x27DCA58
	protected void TriggerDataCallback(int value) { }

	[IDTag(3)]
	// RVA: 0x27DDF10 Offset: 0x27DDF10 VA: 0x27DDF10
	protected void TriggerDataCallback(float value) { }

	[IDTag(1)]
	// RVA: 0x27DC694 Offset: 0x27DC694 VA: 0x27DC694
	protected void TriggerDataCallback(bool value) { }

	[IDTag(0)]
	// RVA: 0x27D6E84 Offset: 0x27D6E84 VA: 0x27D6E84
	protected void TriggerDataCallback(string value) { }

	[IDTag(4)]
	// RVA: 0x27DE09C Offset: 0x27DE09C VA: 0x27DE09C
	protected void TriggerDataCallback(Vector3 value) { }

	[IDTag(5)]
	// RVA: 0x27DE254 Offset: 0x27DE254 VA: 0x27DE254
	protected void TriggerDataCallback(Quaternion value) { }

	[IDTag(6)]
	// RVA: 0x27DE418 Offset: 0x27DE418 VA: 0x27DE418
	protected void TriggerDataCallback(MutableValue value) { }

	// RVA: 0x27D943C Offset: 0x27D943C VA: 0x27D943C
	protected void .ctor() { }
}
