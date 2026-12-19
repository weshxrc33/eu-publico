// Dll : Assembly-CSharp.dll
// Namespace: LitJson
public sealed class ImporterFunc<TJson, TValue> : MulticastDelegate // TypeDefIndex: 1320
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8109E9C Offset: 0x8109E9C VA: 0x8109E9C
	|-ImporterFunc<double, float>..ctor
	|
	|-RVA: 0x810A2C8 Offset: 0x810A2C8 VA: 0x810A2C8
	|-ImporterFunc<object, object>..ctor
	|
	|-RVA: 0x810A6F0 Offset: 0x810A6F0 VA: 0x810A6F0
	|-ImporterFunc<object, Vector3>..ctor
	|
	|-RVA: 0x810ADDC Offset: 0x810ADDC VA: 0x810ADDC
	|-ImporterFunc<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual TValue Invoke(TJson input);
	/* GenericInstMethod :
	|
	|-RVA: 0x8109F40 Offset: 0x8109F40 VA: 0x8109F40
	|-ImporterFunc<double, float>.Invoke
	|
	|-RVA: 0x810A3EC Offset: 0x810A3EC VA: 0x810A3EC
	|-ImporterFunc<object, object>.Invoke
	|
	|-RVA: 0x810A814 Offset: 0x810A814 VA: 0x810A814
	|-ImporterFunc<object, Vector3>.Invoke
	|
	|-RVA: 0x810AEF0 Offset: 0x810AEF0 VA: 0x810AEF0
	|-ImporterFunc<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(TJson input, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x8109F54 Offset: 0x8109F54 VA: 0x8109F54
	|-ImporterFunc<double, float>.BeginInvoke
	|
	|-RVA: 0x810A400 Offset: 0x810A400 VA: 0x810A400
	|-ImporterFunc<object, object>.BeginInvoke
	|
	|-RVA: 0x810A828 Offset: 0x810A828 VA: 0x810A828
	|-ImporterFunc<object, Vector3>.BeginInvoke
	|
	|-RVA: 0x810AF04 Offset: 0x810AF04 VA: 0x810AF04
	|-ImporterFunc<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual TValue EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x810A010 Offset: 0x810A010 VA: 0x810A010
	|-ImporterFunc<double, float>.EndInvoke
	|
	|-RVA: 0x810A450 Offset: 0x810A450 VA: 0x810A450
	|-ImporterFunc<object, object>.EndInvoke
	|
	|-RVA: 0x810A878 Offset: 0x810A878 VA: 0x810A878
	|-ImporterFunc<object, Vector3>.EndInvoke
	|
	|-RVA: 0x810AFB8 Offset: 0x810AFB8 VA: 0x810AFB8
	|-ImporterFunc<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.EndInvoke
	*/
}
