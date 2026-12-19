// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Events
[Serializable]
public class UnityEvent<T0> : UnityEventBase // TypeDefIndex: 42526
{

	// Fields
	private object[] m_InvokeArray; // 0x0

	// Methods

	[RequiredByNativeCode]
	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8667ECC Offset: 0x8667ECC VA: 0x8667ECC
	|-UnityEvent<Color>..ctor
	|
	|-RVA: 0x8668578 Offset: 0x8668578 VA: 0x8668578
	|-UnityEvent<int>..ctor
	|
	|-RVA: 0x8668BF4 Offset: 0x8668BF4 VA: 0x8668BF4
	|-UnityEvent<object>..ctor
	|
	|-RVA: 0x8669230 Offset: 0x8669230 VA: 0x8669230
	|-UnityEvent<TypeInfo>..ctor
	|
	|-RVA: 0x86698C8 Offset: 0x86698C8 VA: 0x86698C8
	|-UnityEvent<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void AddListener(UnityAction<T0> call) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8667EFC Offset: 0x8667EFC VA: 0x8667EFC
	|-UnityEvent<Color>.AddListener
	|
	|-RVA: 0x86685A8 Offset: 0x86685A8 VA: 0x86685A8
	|-UnityEvent<int>.AddListener
	|
	|-RVA: 0x8668C24 Offset: 0x8668C24 VA: 0x8668C24
	|-UnityEvent<object>.AddListener
	|
	|-RVA: 0x8669260 Offset: 0x8669260 VA: 0x8669260
	|-UnityEvent<TypeInfo>.AddListener
	|
	|-RVA: 0x86698F8 Offset: 0x86698F8 VA: 0x86698F8
	|-UnityEvent<__Il2CppFullySharedGenericType>.AddListener
	*/

	// RVA: -1 Offset: -1
	public void RemoveListener(UnityAction<T0> call) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8667F54 Offset: 0x8667F54 VA: 0x8667F54
	|-UnityEvent<Color>.RemoveListener
	|
	|-RVA: 0x8668600 Offset: 0x8668600 VA: 0x8668600
	|-UnityEvent<int>.RemoveListener
	|
	|-RVA: 0x8668C7C Offset: 0x8668C7C VA: 0x8668C7C
	|-UnityEvent<object>.RemoveListener
	|
	|-RVA: 0x86692B8 Offset: 0x86692B8 VA: 0x86692B8
	|-UnityEvent<TypeInfo>.RemoveListener
	|
	|-RVA: 0x8669988 Offset: 0x8669988 VA: 0x8669988
	|-UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected override MethodInfo FindMethod_Impl(string name, Type targetObjType) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8667F9C Offset: 0x8667F9C VA: 0x8667F9C
	|-UnityEvent<Color>.FindMethod_Impl
	|
	|-RVA: 0x8668648 Offset: 0x8668648 VA: 0x8668648
	|-UnityEvent<int>.FindMethod_Impl
	|
	|-RVA: 0x8668CC4 Offset: 0x8668CC4 VA: 0x8668CC4
	|-UnityEvent<object>.FindMethod_Impl
	|
	|-RVA: 0x8669300 Offset: 0x8669300 VA: 0x8669300
	|-UnityEvent<TypeInfo>.FindMethod_Impl
	|
	|-RVA: 0x86699D0 Offset: 0x86699D0 VA: 0x86699D0
	|-UnityEvent<__Il2CppFullySharedGenericType>.FindMethod_Impl
	*/

	// RVA: -1 Offset: -1 Slot: 7
	internal override BaseInvokableCall GetDelegate(object target, MethodInfo theFunction) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86680D0 Offset: 0x86680D0 VA: 0x86680D0
	|-UnityEvent<Color>.GetDelegate
	|
	|-RVA: 0x866877C Offset: 0x866877C VA: 0x866877C
	|-UnityEvent<int>.GetDelegate
	|
	|-RVA: 0x8668DF8 Offset: 0x8668DF8 VA: 0x8668DF8
	|-UnityEvent<object>.GetDelegate
	|
	|-RVA: 0x8669434 Offset: 0x8669434 VA: 0x8669434
	|-UnityEvent<TypeInfo>.GetDelegate
	|
	|-RVA: 0x8669B04 Offset: 0x8669B04 VA: 0x8669B04
	|-UnityEvent<__Il2CppFullySharedGenericType>.GetDelegate
	*/

	// RVA: -1 Offset: -1
	private static BaseInvokableCall GetDelegate(UnityAction<T0> action) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x866818C Offset: 0x866818C VA: 0x866818C
	|-UnityEvent<Color>.GetDelegate
	|
	|-RVA: 0x8668838 Offset: 0x8668838 VA: 0x8668838
	|-UnityEvent<int>.GetDelegate
	|
	|-RVA: 0x8668EB4 Offset: 0x8668EB4 VA: 0x8668EB4
	|-UnityEvent<object>.GetDelegate
	|
	|-RVA: 0x86694F0 Offset: 0x86694F0 VA: 0x86694F0
	|-UnityEvent<TypeInfo>.GetDelegate
	|
	|-RVA: 0x8669BE8 Offset: 0x8669BE8 VA: 0x8669BE8
	|-UnityEvent<__Il2CppFullySharedGenericType>.GetDelegate
	*/

	// RVA: -1 Offset: -1
	public void Invoke(T0 arg0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8668278 Offset: 0x8668278 VA: 0x8668278
	|-UnityEvent<Color>.Invoke
	|
	|-RVA: 0x8668924 Offset: 0x8668924 VA: 0x8668924
	|-UnityEvent<int>.Invoke
	|
	|-RVA: 0x8668FA0 Offset: 0x8668FA0 VA: 0x8668FA0
	|-UnityEvent<object>.Invoke
	|
	|-RVA: 0x86695DC Offset: 0x86695DC VA: 0x86695DC
	|-UnityEvent<TypeInfo>.Invoke
	|
	|-RVA: 0x8669D24 Offset: 0x8669D24 VA: 0x8669D24
	|-UnityEvent<__Il2CppFullySharedGenericType>.Invoke
	*/
}
