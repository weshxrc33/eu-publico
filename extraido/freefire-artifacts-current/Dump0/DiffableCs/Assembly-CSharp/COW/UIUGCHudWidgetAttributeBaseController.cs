// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIUGCHudWidgetAttributeBaseController : UIBaseController // TypeDefIndex: 19444
{

	// Fields
	protected RecordUGCHudWidgetAttributeCommand m_RecordCommand; // 0xB0

	// Properties
	public abstract object AttributeObject { get; set; }

	// Methods

	//  Slot: 56
	protected abstract UIUGCHudWidgetAttributeEnum GetAttributeEnum();

	//  Slot: 57
	public abstract object get_AttributeObject();

	//  Slot: 58
	public abstract void set_AttributeObject(object value);

	//  Slot: 59
	public abstract void SetAttributeDirty();

	// RVA: 0x2BB6E38 Offset: 0x2BB6E38 VA: 0x2BB6E38 Slot: 60
	public virtual void InitDepth(int startDepth) { }

	// RVA: 0x2BB6F88 Offset: 0x2BB6F88 VA: 0x2BB6F88
	protected void StartRecordCommand() { }

	// RVA: 0x2BB7098 Offset: 0x2BB7098 VA: 0x2BB7098
	protected void EndRecordCommand() { }

	// RVA: 0x2BB7194 Offset: 0x2BB7194 VA: 0x2BB7194
	protected void .ctor() { }
}
