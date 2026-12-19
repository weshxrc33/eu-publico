// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UIUGCHudWidgetAttributeController<T> : UIUGCHudWidgetAttributeBaseController // TypeDefIndex: 19435
{

	// Fields
	protected T m_AttributeData; // 0x0
	protected Action<T> m_GetAction; // 0x0

	// Properties
	public abstract T AttributeData { get; set; }
	public override object AttributeObject { get; set; }

	// Methods

	//  Slot: 61
	public abstract T get_AttributeData();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-UIUGCHudWidgetAttributeController<__Il2CppFullySharedGenericType>.get_AttributeData
	*/

	//  Slot: 62
	public abstract void set_AttributeData(T value);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-UIUGCHudWidgetAttributeController<__Il2CppFullySharedGenericType>.set_AttributeData
	*/

	// RVA: -1 Offset: -1
	public void BindAttribute(T initValue, Action<T> get) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86619D4 Offset: 0x86619D4 VA: 0x86619D4
	|-UIUGCHudWidgetAttributeController<bool>.BindAttribute
	|
	|-RVA: 0x8661C0C Offset: 0x8661C0C VA: 0x8661C0C
	|-UIUGCHudWidgetAttributeController<Color>.BindAttribute
	|
	|-RVA: 0x8661EB4 Offset: 0x8661EB4 VA: 0x8661EB4
	|-UIUGCHudWidgetAttributeController<int>.BindAttribute
	|
	|-RVA: 0x86620EC Offset: 0x86620EC VA: 0x86620EC
	|-UIUGCHudWidgetAttributeController<Int32Enum>.BindAttribute
	|
	|-RVA: 0x8662324 Offset: 0x8662324 VA: 0x8662324
	|-UIUGCHudWidgetAttributeController<object>.BindAttribute
	|
	|-RVA: 0x8662510 Offset: 0x8662510 VA: 0x8662510
	|-UIUGCHudWidgetAttributeController<Vector2Int>.BindAttribute
	|
	|-RVA: 0x8662748 Offset: 0x8662748 VA: 0x8662748
	|-UIUGCHudWidgetAttributeController<__Il2CppFullySharedGenericType>.BindAttribute
	|
	|-RVA: 0x8662EE8 Offset: 0x8662EE8 VA: 0x8662EE8
	|-UIUGCHudWidgetAttributeController<UIUGCHudWidgetAttributeTransformController.TransformData>.BindAttribute
	*/

	// RVA: -1 Offset: -1 Slot: 59
	public override void SetAttributeDirty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8661A1C Offset: 0x8661A1C VA: 0x8661A1C
	|-UIUGCHudWidgetAttributeController<bool>.SetAttributeDirty
	|
	|-RVA: 0x8661C78 Offset: 0x8661C78 VA: 0x8661C78
	|-UIUGCHudWidgetAttributeController<Color>.SetAttributeDirty
	|
	|-RVA: 0x8661EFC Offset: 0x8661EFC VA: 0x8661EFC
	|-UIUGCHudWidgetAttributeController<int>.SetAttributeDirty
	|
	|-RVA: 0x8662134 Offset: 0x8662134 VA: 0x8662134
	|-UIUGCHudWidgetAttributeController<Int32Enum>.SetAttributeDirty
	|
	|-RVA: 0x866236C Offset: 0x866236C VA: 0x866236C
	|-UIUGCHudWidgetAttributeController<object>.SetAttributeDirty
	|
	|-RVA: 0x8662558 Offset: 0x8662558 VA: 0x8662558
	|-UIUGCHudWidgetAttributeController<Vector2Int>.SetAttributeDirty
	|
	|-RVA: 0x86628F8 Offset: 0x86628F8 VA: 0x86628F8
	|-UIUGCHudWidgetAttributeController<__Il2CppFullySharedGenericType>.SetAttributeDirty
	|
	|-RVA: 0x8662F5C Offset: 0x8662F5C VA: 0x8662F5C
	|-UIUGCHudWidgetAttributeController<UIUGCHudWidgetAttributeTransformController.TransformData>.SetAttributeDirty
	*/

	// RVA: -1 Offset: -1 Slot: 63
	public virtual void InitAttribute(T data) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8661AF4 Offset: 0x8661AF4 VA: 0x8661AF4
	|-UIUGCHudWidgetAttributeController<bool>.InitAttribute
	|
	|-RVA: 0x8661D78 Offset: 0x8661D78 VA: 0x8661D78
	|-UIUGCHudWidgetAttributeController<Color>.InitAttribute
	|
	|-RVA: 0x8661FD4 Offset: 0x8661FD4 VA: 0x8661FD4
	|-UIUGCHudWidgetAttributeController<int>.InitAttribute
	|
	|-RVA: 0x866220C Offset: 0x866220C VA: 0x866220C
	|-UIUGCHudWidgetAttributeController<Int32Enum>.InitAttribute
	|
	|-RVA: 0x8662444 Offset: 0x8662444 VA: 0x8662444
	|-UIUGCHudWidgetAttributeController<object>.InitAttribute
	|
	|-RVA: 0x8662630 Offset: 0x8662630 VA: 0x8662630
	|-UIUGCHudWidgetAttributeController<Vector2Int>.InitAttribute
	|
	|-RVA: 0x8662B50 Offset: 0x8662B50 VA: 0x8662B50
	|-UIUGCHudWidgetAttributeController<__Il2CppFullySharedGenericType>.InitAttribute
	|
	|-RVA: 0x8663060 Offset: 0x8663060 VA: 0x8663060
	|-UIUGCHudWidgetAttributeController<UIUGCHudWidgetAttributeTransformController.TransformData>.InitAttribute
	*/

	// RVA: -1 Offset: -1 Slot: 57
	public override object get_AttributeObject() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8661AFC Offset: 0x8661AFC VA: 0x8661AFC
	|-UIUGCHudWidgetAttributeController<bool>.get_AttributeObject
	|
	|-RVA: 0x8661D84 Offset: 0x8661D84 VA: 0x8661D84
	|-UIUGCHudWidgetAttributeController<Color>.get_AttributeObject
	|
	|-RVA: 0x8661FDC Offset: 0x8661FDC VA: 0x8661FDC
	|-UIUGCHudWidgetAttributeController<int>.get_AttributeObject
	|
	|-RVA: 0x8662214 Offset: 0x8662214 VA: 0x8662214
	|-UIUGCHudWidgetAttributeController<Int32Enum>.get_AttributeObject
	|
	|-RVA: 0x866244C Offset: 0x866244C VA: 0x866244C
	|-UIUGCHudWidgetAttributeController<object>.get_AttributeObject
	|
	|-RVA: 0x8662638 Offset: 0x8662638 VA: 0x8662638
	|-UIUGCHudWidgetAttributeController<Vector2Int>.get_AttributeObject
	|
	|-RVA: 0x8662C88 Offset: 0x8662C88 VA: 0x8662C88
	|-UIUGCHudWidgetAttributeController<__Il2CppFullySharedGenericType>.get_AttributeObject
	|
	|-RVA: 0x8663074 Offset: 0x8663074 VA: 0x8663074
	|-UIUGCHudWidgetAttributeController<UIUGCHudWidgetAttributeTransformController.TransformData>.get_AttributeObject
	*/

	// RVA: -1 Offset: -1 Slot: 58
	public override void set_AttributeObject(object value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8661B4C Offset: 0x8661B4C VA: 0x8661B4C
	|-UIUGCHudWidgetAttributeController<bool>.set_AttributeObject
	|
	|-RVA: 0x8661DD4 Offset: 0x8661DD4 VA: 0x8661DD4
	|-UIUGCHudWidgetAttributeController<Color>.set_AttributeObject
	|
	|-RVA: 0x866202C Offset: 0x866202C VA: 0x866202C
	|-UIUGCHudWidgetAttributeController<int>.set_AttributeObject
	|
	|-RVA: 0x8662264 Offset: 0x8662264 VA: 0x8662264
	|-UIUGCHudWidgetAttributeController<Int32Enum>.set_AttributeObject
	|
	|-RVA: 0x8662454 Offset: 0x8662454 VA: 0x8662454
	|-UIUGCHudWidgetAttributeController<object>.set_AttributeObject
	|
	|-RVA: 0x8662688 Offset: 0x8662688 VA: 0x8662688
	|-UIUGCHudWidgetAttributeController<Vector2Int>.set_AttributeObject
	|
	|-RVA: 0x8662D88 Offset: 0x8662D88 VA: 0x8662D88
	|-UIUGCHudWidgetAttributeController<__Il2CppFullySharedGenericType>.set_AttributeObject
	|
	|-RVA: 0x86630CC Offset: 0x86630CC VA: 0x86630CC
	|-UIUGCHudWidgetAttributeController<UIUGCHudWidgetAttributeTransformController.TransformData>.set_AttributeObject
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8661C04 Offset: 0x8661C04 VA: 0x8661C04
	|-UIUGCHudWidgetAttributeController<bool>..ctor
	|
	|-RVA: 0x8661EAC Offset: 0x8661EAC VA: 0x8661EAC
	|-UIUGCHudWidgetAttributeController<Color>..ctor
	|
	|-RVA: 0x86620E4 Offset: 0x86620E4 VA: 0x86620E4
	|-UIUGCHudWidgetAttributeController<int>..ctor
	|
	|-RVA: 0x866231C Offset: 0x866231C VA: 0x866231C
	|-UIUGCHudWidgetAttributeController<Int32Enum>..ctor
	|
	|-RVA: 0x8662508 Offset: 0x8662508 VA: 0x8662508
	|-UIUGCHudWidgetAttributeController<object>..ctor
	|
	|-RVA: 0x8662740 Offset: 0x8662740 VA: 0x8662740
	|-UIUGCHudWidgetAttributeController<Vector2Int>..ctor
	|
	|-RVA: 0x8662EE0 Offset: 0x8662EE0 VA: 0x8662EE0
	|-UIUGCHudWidgetAttributeController<__Il2CppFullySharedGenericType>..ctor
	|
	|-RVA: 0x86631AC Offset: 0x86631AC VA: 0x86631AC
	|-UIUGCHudWidgetAttributeController<UIUGCHudWidgetAttributeTransformController.TransformData>..ctor
	*/
}
