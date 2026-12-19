// Dll : mscorlib.dll
// Namespace: System
public sealed class EventHandler<TEventArgs> : MulticastDelegate // TypeDefIndex: 39977
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8074DDC Offset: 0x8074DDC VA: 0x8074DDC
	|-EventHandler<object>..ctor
	|
	|-RVA: 0x8075438 Offset: 0x8075438 VA: 0x8075438
	|-EventHandler<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(object sender, TEventArgs e);
	/* GenericInstMethod :
	|
	|-RVA: 0x8074EF0 Offset: 0x8074EF0 VA: 0x8074EF0
	|-EventHandler<object>.Invoke
	|
	|-RVA: 0x8075550 Offset: 0x8075550 VA: 0x8075550
	|-EventHandler<__Il2CppFullySharedGenericType>.Invoke
	*/
}
