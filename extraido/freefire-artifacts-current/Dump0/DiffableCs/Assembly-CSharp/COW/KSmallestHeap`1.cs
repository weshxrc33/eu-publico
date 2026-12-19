// Dll : Assembly-CSharp.dll
// Namespace: COW
public class KSmallestHeap<T> : KSmallestHeap // TypeDefIndex: 14258
{

	// Fields
	private T[] objs; // 0x0
	private T tempObjs; // 0x0

	// Properties
	public T HeadHeapObject { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(int maxEntries) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817B278 Offset: 0x817B278 VA: 0x817B278
	|-KSmallestHeap<int>..ctor
	|
	|-RVA: 0x817B988 Offset: 0x817B988 VA: 0x817B988
	|-KSmallestHeap<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public T get_HeadHeapObject() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817B2F0 Offset: 0x817B2F0 VA: 0x817B2F0
	|-KSmallestHeap<int>.get_HeadHeapObject
	|
	|-RVA: 0x817BA44 Offset: 0x817BA44 VA: 0x817BA44
	|-KSmallestHeap<__Il2CppFullySharedGenericType>.get_HeadHeapObject
	*/

	// RVA: -1 Offset: -1 Slot: 4
	protected override void Swap(int A, int B) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817B320 Offset: 0x817B320 VA: 0x817B320
	|-KSmallestHeap<int>.Swap
	|
	|-RVA: 0x817BB14 Offset: 0x817BB14 VA: 0x817BB14
	|-KSmallestHeap<__Il2CppFullySharedGenericType>.Swap
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public override void PushValue(float h) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817B3B0 Offset: 0x817B3B0 VA: 0x817B3B0
	|-KSmallestHeap<int>.PushValue
	|
	|-RVA: 0x817BF24 Offset: 0x817BF24 VA: 0x817BF24
	|-KSmallestHeap<__Il2CppFullySharedGenericType>.PushValue
	*/

	// RVA: -1 Offset: -1
	public void PushObj(T obj, float h) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817B3FC Offset: 0x817B3FC VA: 0x817B3FC
	|-KSmallestHeap<int>.PushObj
	|
	|-RVA: 0x817BF70 Offset: 0x817BF70 VA: 0x817BF70
	|-KSmallestHeap<__Il2CppFullySharedGenericType>.PushObj
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public override float PopValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817B4F4 Offset: 0x817B4F4 VA: 0x817B4F4
	|-KSmallestHeap<int>.PopValue
	|
	|-RVA: 0x817C2D8 Offset: 0x817C2D8 VA: 0x817C2D8
	|-KSmallestHeap<__Il2CppFullySharedGenericType>.PopValue
	*/

	// RVA: -1 Offset: -1
	public T PopObj() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817B540 Offset: 0x817B540 VA: 0x817B540
	|-KSmallestHeap<int>.PopObj
	|
	|-RVA: 0x817C324 Offset: 0x817C324 VA: 0x817C324
	|-KSmallestHeap<__Il2CppFullySharedGenericType>.PopObj
	*/

	// RVA: -1 Offset: -1
	public T PopObj(ref float heapValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817B610 Offset: 0x817B610 VA: 0x817B610
	|-KSmallestHeap<int>.PopObj
	|
	|-RVA: 0x817C604 Offset: 0x817C604 VA: 0x817C604
	|-KSmallestHeap<__Il2CppFullySharedGenericType>.PopObj
	*/

	// RVA: -1 Offset: -1
	public void FlushResult(List<T> resultList, List<float> heapList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x817B6BC Offset: 0x817B6BC VA: 0x817B6BC
	|-KSmallestHeap<int>.FlushResult
	|
	|-RVA: 0x817C784 Offset: 0x817C784 VA: 0x817C784
	|-KSmallestHeap<__Il2CppFullySharedGenericType>.FlushResult
	*/
}
