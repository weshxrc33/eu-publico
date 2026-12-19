// Dll : mscorlib.dll
// Namespace: System.Buffers
public abstract class MemoryManager<T> // TypeDefIndex: 41416
{

	// Methods

	//  Slot: 4
	public abstract Span<T> GetSpan();
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-MemoryManager<__Il2CppFullySharedGenericType>.GetSpan
	*/

	//  Slot: 5
	public abstract MemoryHandle Pin(int elementIndex = 0);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-MemoryManager<__Il2CppFullySharedGenericType>.Pin
	*/

	// RVA: -1 Offset: -1 Slot: 6
	protected internal virtual bool TryGetArray(out ArraySegment<T> segment) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841F560 Offset: 0x841F560 VA: 0x841F560
	|-MemoryManager<byte>.TryGetArray
	|
	|-RVA: 0x841F56C Offset: 0x841F56C VA: 0x841F56C
	|-MemoryManager<__Il2CppFullySharedGenericType>.TryGetArray
	*/
}
