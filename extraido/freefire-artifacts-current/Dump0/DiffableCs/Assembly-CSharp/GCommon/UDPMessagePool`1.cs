// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class UDPMessagePool<T> : UPDMessagePoolInterface // TypeDefIndex: 39134
{

	// Fields
	private Queue<UDPClientMessageBase> m_FreeList; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8646D24 Offset: 0x8646D24 VA: 0x8646D24
	|-UDPMessagePool<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8646E64 Offset: 0x8646E64 VA: 0x8646E64
	|-UDPMessagePool<object>.Get
	*/

	// RVA: -1 Offset: -1
	public void Put(T v) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647040 Offset: 0x8647040 VA: 0x8647040
	|-UDPMessagePool<object>.Put
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8647208 Offset: 0x8647208 VA: 0x8647208
	|-UDPMessagePool<object>.Clear
	*/
}
