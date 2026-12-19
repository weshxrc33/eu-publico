// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MinHeap<T> : MinHeap // TypeDefIndex: 14260
{

	// Fields
	private T[] objs; // 0x0
	private T tempObjs; // 0x0

	// Properties
	public T HeadHeapObject { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(int maxNodes = 2048) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x842330C Offset: 0x842330C VA: 0x842330C
	|-MinHeap<object>..ctor
	|
	|-RVA: 0x8423B50 Offset: 0x8423B50 VA: 0x8423B50
	|-MinHeap<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public T get_HeadHeapObject() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8423384 Offset: 0x8423384 VA: 0x8423384
	|-MinHeap<object>.get_HeadHeapObject
	|
	|-RVA: 0x8423C0C Offset: 0x8423C0C VA: 0x8423C0C
	|-MinHeap<__Il2CppFullySharedGenericType>.get_HeadHeapObject
	*/

	// RVA: -1 Offset: -1 Slot: 4
	protected override void Swap(int A, int B) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84233B4 Offset: 0x84233B4 VA: 0x84233B4
	|-MinHeap<object>.Swap
	|
	|-RVA: 0x8423CDC Offset: 0x8423CDC VA: 0x8423CDC
	|-MinHeap<__Il2CppFullySharedGenericType>.Swap
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public override void PushValue(float h) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84234DC Offset: 0x84234DC VA: 0x84234DC
	|-MinHeap<object>.PushValue
	|
	|-RVA: 0x84240EC Offset: 0x84240EC VA: 0x84240EC
	|-MinHeap<__Il2CppFullySharedGenericType>.PushValue
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public override float PopValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8423528 Offset: 0x8423528 VA: 0x8423528
	|-MinHeap<object>.PopValue
	|
	|-RVA: 0x8424138 Offset: 0x8424138 VA: 0x8424138
	|-MinHeap<__Il2CppFullySharedGenericType>.PopValue
	*/

	// RVA: -1 Offset: -1
	public void PushObj(T obj, float h) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8423574 Offset: 0x8423574 VA: 0x8423574
	|-MinHeap<object>.PushObj
	|
	|-RVA: 0x8424184 Offset: 0x8424184 VA: 0x8424184
	|-MinHeap<__Il2CppFullySharedGenericType>.PushObj
	*/

	// RVA: -1 Offset: -1
	public T PopObj() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8423628 Offset: 0x8423628 VA: 0x8423628
	|-MinHeap<object>.PopObj
	|
	|-RVA: 0x84243A8 Offset: 0x84243A8 VA: 0x84243A8
	|-MinHeap<__Il2CppFullySharedGenericType>.PopObj
	*/

	// RVA: -1 Offset: -1
	public T PopObj(ref float heapValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8423730 Offset: 0x8423730 VA: 0x8423730
	|-MinHeap<object>.PopObj
	|
	|-RVA: 0x84247A0 Offset: 0x84247A0 VA: 0x84247A0
	|-MinHeap<__Il2CppFullySharedGenericType>.PopObj
	*/

	// RVA: -1 Offset: -1 Slot: 5
	protected override void UpsizeHeap() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84237DC Offset: 0x84237DC VA: 0x84237DC
	|-MinHeap<object>.UpsizeHeap
	|
	|-RVA: 0x8424920 Offset: 0x8424920 VA: 0x8424920
	|-MinHeap<__Il2CppFullySharedGenericType>.UpsizeHeap
	*/

	// RVA: -1 Offset: -1
	public void FlushResult(List<T> resultList, List<float> heapList) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8423874 Offset: 0x8423874 VA: 0x8423874
	|-MinHeap<object>.FlushResult
	|
	|-RVA: 0x8424A1C Offset: 0x8424A1C VA: 0x8424A1C
	|-MinHeap<__Il2CppFullySharedGenericType>.FlushResult
	*/
}
