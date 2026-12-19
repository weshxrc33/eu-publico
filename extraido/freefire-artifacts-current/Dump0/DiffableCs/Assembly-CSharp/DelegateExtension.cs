// Dll : Assembly-CSharp.dll
// Namespace: 
[Extension]
public static class DelegateExtension // TypeDefIndex: 897
{

	// Methods

	[Extension]
	// RVA: 0x1581AA0 Offset: 0x1581AA0 VA: 0x1581AA0
	public static void SafeInvoke(Action self) { }

	[Extension]
	// RVA: -1 Offset: -1
	public static void SafeInvoke<T>(Action<T> self, T t) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F8214 Offset: 0x78F8214 VA: 0x78F8214
	|-DelegateExtension.SafeInvoke<bool>
	|
	|-RVA: 0x78F828C Offset: 0x78F828C VA: 0x78F828C
	|-DelegateExtension.SafeInvoke<int>
	|
	|-RVA: 0x78F8304 Offset: 0x78F8304 VA: 0x78F8304
	|-DelegateExtension.SafeInvoke<Int32Enum>
	|
	|-RVA: 0x78F837C Offset: 0x78F837C VA: 0x78F837C
	|-DelegateExtension.SafeInvoke<object>
	|
	|-RVA: 0x78F83F4 Offset: 0x78F83F4 VA: 0x78F83F4
	|-DelegateExtension.SafeInvoke<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static void SafeInvoke<T1, T2>(Action<T1, T2> self, T1 t1, T2 t2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78F8584 Offset: 0x78F8584 VA: 0x78F8584
	|-DelegateExtension.SafeInvoke<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>
	*/
}
