// Dll : Assembly-CSharp.dll
// Namespace: FFVoice
public sealed class ExporterFunc<T> : MulticastDelegate // TypeDefIndex: 1394
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8075DC0 Offset: 0x8075DC0 VA: 0x8075DC0
	|-ExporterFunc<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(T obj, JsonWriter writer);
	/* GenericInstMethod :
	|
	|-RVA: 0x8075ED8 Offset: 0x8075ED8 VA: 0x8075ED8
	|-ExporterFunc<__Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(T obj, JsonWriter writer, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x8075EEC Offset: 0x8075EEC VA: 0x8075EEC
	|-ExporterFunc<__Il2CppFullySharedGenericType>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x8075FAC Offset: 0x8075FAC VA: 0x8075FAC
	|-ExporterFunc<__Il2CppFullySharedGenericType>.EndInvoke
	*/
}
