// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public sealed class ImporterFunc<TJson, TValue> : MulticastDelegate // TypeDefIndex: 1396
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8109B88 Offset: 0x8109B88 VA: 0x8109B88
	|-ImporterFunc<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual TValue Invoke(TJson input);
	/* GenericInstMethod :
	|
	|-RVA: 0x8109C9C Offset: 0x8109C9C VA: 0x8109C9C
	|-ImporterFunc<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(TJson input, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x8109CB0 Offset: 0x8109CB0 VA: 0x8109CB0
	|-ImporterFunc<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual TValue EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x8109D64 Offset: 0x8109D64 VA: 0x8109D64
	|-ImporterFunc<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.EndInvoke
	*/
}
