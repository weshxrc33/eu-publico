// Dll : mscorlib.dll
// Namespace: System.Reflection
internal sealed class Getter<T, R> : MulticastDelegate // TypeDefIndex: 41094
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80CA96C Offset: 0x80CA96C VA: 0x80CA96C
	|-Getter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual R Invoke(T _this);
	/* GenericInstMethod :
	|
	|-RVA: 0x80CAA80 Offset: 0x80CAA80 VA: 0x80CAA80
	|-Getter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(T _this, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x80CAA94 Offset: 0x80CAA94 VA: 0x80CAA94
	|-Getter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual R EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x80CAB48 Offset: 0x80CAB48 VA: 0x80CAB48
	|-Getter<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.EndInvoke
	*/
}
