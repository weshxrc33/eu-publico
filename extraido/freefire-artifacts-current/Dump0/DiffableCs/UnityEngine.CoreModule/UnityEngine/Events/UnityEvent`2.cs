// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Events
[Serializable]
public class UnityEvent<T0, T1> : UnityEventBase // TypeDefIndex: 42528
{

	// Fields
	private object[] m_InvokeArray; // 0x0

	// Methods

	[RequiredByNativeCode]
	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866A0FC Offset: 0x866A0FC VA: 0x866A0FC
	|-UnityEvent<object, object>..ctor
	|
	|-RVA: 0x866A780 Offset: 0x866A780 VA: 0x866A780
	|-UnityEvent<object, TypeInfo>..ctor
	|
	|-RVA: 0x866AE3C Offset: 0x866AE3C VA: 0x866AE3C
	|-UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void AddListener(UnityAction<T0, T1> call) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866A12C Offset: 0x866A12C VA: 0x866A12C
	|-UnityEvent<object, object>.AddListener
	|
	|-RVA: 0x866A7B0 Offset: 0x866A7B0 VA: 0x866A7B0
	|-UnityEvent<object, TypeInfo>.AddListener
	|
	|-RVA: 0x866AE6C Offset: 0x866AE6C VA: 0x866AE6C
	|-UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected override MethodInfo FindMethod_Impl(string name, Type targetObjType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866A184 Offset: 0x866A184 VA: 0x866A184
	|-UnityEvent<object, object>.FindMethod_Impl
	|
	|-RVA: 0x866A808 Offset: 0x866A808 VA: 0x866A808
	|-UnityEvent<object, TypeInfo>.FindMethod_Impl
	|
	|-RVA: 0x866AEFC Offset: 0x866AEFC VA: 0x866AEFC
	|-UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.FindMethod_Impl
	*/

	// RVA: -1 Offset: -1 Slot: 7
	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866A314 Offset: 0x866A314 VA: 0x866A314
	|-UnityEvent<object, object>.GetDelegate
	|
	|-RVA: 0x866A998 Offset: 0x866A998 VA: 0x866A998
	|-UnityEvent<object, TypeInfo>.GetDelegate
	|
	|-RVA: 0x866B08C Offset: 0x866B08C VA: 0x866B08C
	|-UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetDelegate
	*/

	// RVA: -1 Offset: -1
	private static BaseInvokableCall GetDelegate(UnityAction<T0, T1> action) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866A3D0 Offset: 0x866A3D0 VA: 0x866A3D0
	|-UnityEvent<object, object>.GetDelegate
	|
	|-RVA: 0x866AA54 Offset: 0x866AA54 VA: 0x866AA54
	|-UnityEvent<object, TypeInfo>.GetDelegate
	|
	|-RVA: 0x866B170 Offset: 0x866B170 VA: 0x866B170
	|-UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetDelegate
	*/

	// RVA: -1 Offset: -1
	public void Invoke(T0 arg0, T1 arg1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866A4BC Offset: 0x866A4BC VA: 0x866A4BC
	|-UnityEvent<object, object>.Invoke
	|
	|-RVA: 0x866AB40 Offset: 0x866AB40 VA: 0x866AB40
	|-UnityEvent<object, TypeInfo>.Invoke
	|
	|-RVA: 0x866B2AC Offset: 0x866B2AC VA: 0x866B2AC
	|-UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/
}
