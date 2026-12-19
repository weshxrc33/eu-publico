// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
internal struct LargeArrayBuilder<T> // TypeDefIndex: 41379
{

	// Fields
	private readonly int _maxCapacity; // 0x0
	private T[] _first; // 0x0
	private ArrayBuilder<T[]> _buffers; // 0x0
	private T[] _current; // 0x0
	private int _index; // 0x0
	private int _count; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(bool initialize) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8209FB4 Offset: 0x8209FB4 VA: 0x8209FB4
	|-LargeArrayBuilder<object>..ctor
	|
	|-RVA: 0x820AD10 Offset: 0x820AD10 VA: 0x820AD10
	|-LargeArrayBuilder<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int maxCapacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820A070 Offset: 0x820A070 VA: 0x820A070
	|-LargeArrayBuilder<object>..ctor
	|
	|-RVA: 0x820AEA0 Offset: 0x820AEA0 VA: 0x820AEA0
	|-LargeArrayBuilder<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void AddRange(IEnumerable<T> items) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820A188 Offset: 0x820A188 VA: 0x820A188
	|-LargeArrayBuilder<object>.AddRange
	|
	|-RVA: 0x820AF98 Offset: 0x820AF98 VA: 0x820AF98
	|-LargeArrayBuilder<__Il2CppFullySharedGenericType>.AddRange
	*/

	// RVA: -1 Offset: -1
	private void AddWithBufferAllocation(T item, ref T[] destination, ref int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820A5B4 Offset: 0x820A5B4 VA: 0x820A5B4
	|-LargeArrayBuilder<object>.AddWithBufferAllocation
	|
	|-RVA: 0x820B580 Offset: 0x820B580 VA: 0x820B580
	|-LargeArrayBuilder<__Il2CppFullySharedGenericType>.AddWithBufferAllocation
	*/

	// RVA: -1 Offset: -1
	public void CopyTo(T[] array, int arrayIndex, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820A67C Offset: 0x820A67C VA: 0x820A67C
	|-LargeArrayBuilder<object>.CopyTo
	|
	|-RVA: 0x820B81C Offset: 0x820B81C VA: 0x820B81C
	|-LargeArrayBuilder<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1
	public T[] GetBuffer(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820A7C4 Offset: 0x820A7C4 VA: 0x820A7C4
	|-LargeArrayBuilder<object>.GetBuffer
	|
	|-RVA: 0x820B9B4 Offset: 0x820B9B4 VA: 0x820B9B4
	|-LargeArrayBuilder<__Il2CppFullySharedGenericType>.GetBuffer
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820A8CC Offset: 0x820A8CC VA: 0x820A8CC
	|-LargeArrayBuilder<object>.ToArray
	|
	|-RVA: 0x820BBBC Offset: 0x820BBBC VA: 0x820BBBC
	|-LargeArrayBuilder<__Il2CppFullySharedGenericType>.ToArray
	*/

	// RVA: -1 Offset: -1
	public bool TryMove(out T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820AA2C Offset: 0x820AA2C VA: 0x820AA2C
	|-LargeArrayBuilder<object>.TryMove
	|
	|-RVA: 0x820BDC0 Offset: 0x820BDC0 VA: 0x820BDC0
	|-LargeArrayBuilder<__Il2CppFullySharedGenericType>.TryMove
	*/

	// RVA: -1 Offset: -1
	private void AllocateBuffer() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x820AAC4 Offset: 0x820AAC4 VA: 0x820AAC4
	|-LargeArrayBuilder<object>.AllocateBuffer
	|
	|-RVA: 0x820BE58 Offset: 0x820BE58 VA: 0x820BE58
	|-LargeArrayBuilder<__Il2CppFullySharedGenericType>.AllocateBuffer
	*/
}
