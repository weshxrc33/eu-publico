// Dll : Assembly-CSharp.dll
// Namespace: LitJson
public sealed class ExporterFunc<T> : MulticastDelegate // TypeDefIndex: 1318
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x80764EC Offset: 0x80764EC VA: 0x80764EC
	|-ExporterFunc<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual void Invoke(T obj, JsonWriter writer);
	/* GenericInstMethod :
	|
	|-RVA: 0x8076604 Offset: 0x8076604 VA: 0x8076604
	|-ExporterFunc<__Il2CppFullySharedGenericType>.Invoke
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public virtual IAsyncResult BeginInvoke(T obj, JsonWriter writer, AsyncCallback callback, object object);
	/* GenericInstMethod :
	|
	|-RVA: 0x8076618 Offset: 0x8076618 VA: 0x8076618
	|-ExporterFunc<__Il2CppFullySharedGenericType>.BeginInvoke
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
	/* GenericInstMethod :
	|
	|-RVA: 0x80766D8 Offset: 0x80766D8 VA: 0x80766D8
	|-ExporterFunc<__Il2CppFullySharedGenericType>.EndInvoke
	*/
}
