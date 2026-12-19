// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class RingBuffer<T> : IEnumerable<T>, IEnumerable, ICollection<T>, ICollection // TypeDefIndex: 38702
{

	// Fields
	protected int head; // 0x0
	protected int tail; // 0x0
	protected int size; // 0x0
	protected T[] buffer; // 0x0
	private bool allowOverflow; // 0x0

	// Properties
	public bool AllowOverflow { get; }
	public int Capacity { get; }
	public int Size { get; }
	public int Count { get; }
	public bool IsReadOnly { get; }
	public object SyncRoot { get; }
	public bool IsSynchronized { get; }

	// Methods

	// RVA: -1 Offset: -1
	public bool get_AllowOverflow() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BE808 Offset: 0x85BE808 VA: 0x85BE808
	|-RingBuffer<Vector3>.get_AllowOverflow
	|
	|-RVA: 0x85BF580 Offset: 0x85BF580 VA: 0x85BF580
	|-RingBuffer<__Il2CppFullySharedGenericType>.get_AllowOverflow
	*/

	// RVA: -1 Offset: -1
	public int get_Capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BE810 Offset: 0x85BE810 VA: 0x85BE810
	|-RingBuffer<Vector3>.get_Capacity
	|
	|-RVA: 0x85BF588 Offset: 0x85BF588 VA: 0x85BF588
	|-RingBuffer<__Il2CppFullySharedGenericType>.get_Capacity
	*/

	// RVA: -1 Offset: -1
	public int get_Size() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BE82C Offset: 0x85BE82C VA: 0x85BE82C
	|-RingBuffer<Vector3>.get_Size
	|
	|-RVA: 0x85BF5A4 Offset: 0x85BF5A4 VA: 0x85BF5A4
	|-RingBuffer<__Il2CppFullySharedGenericType>.get_Size
	*/

	// RVA: -1 Offset: -1
	public T Get() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BE834 Offset: 0x85BE834 VA: 0x85BE834
	|-RingBuffer<Vector3>.Get
	|
	|-RVA: 0x85BF5AC Offset: 0x85BF5AC VA: 0x85BF5AC
	|-RingBuffer<__Il2CppFullySharedGenericType>.Get
	*/

	// RVA: -1 Offset: -1
	public void Put(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BE924 Offset: 0x85BE924 VA: 0x85BE924
	|-RingBuffer<Vector3>.Put
	|
	|-RVA: 0x85BF748 Offset: 0x85BF748 VA: 0x85BF748
	|-RingBuffer<__Il2CppFullySharedGenericType>.Put
	*/

	// RVA: -1 Offset: -1
	protected void addToBuffer(T toAdd, bool overflow) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEA8C Offset: 0x85BEA8C VA: 0x85BEA8C
	|-RingBuffer<Vector3>.addToBuffer
	|
	|-RVA: 0x85BF9FC Offset: 0x85BF9FC VA: 0x85BF9FC
	|-RingBuffer<__Il2CppFullySharedGenericType>.addToBuffer
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEB90 Offset: 0x85BEB90 VA: 0x85BEB90
	|-RingBuffer<Vector3>..ctor
	|
	|-RVA: 0x85BFC84 Offset: 0x85BFC84 VA: 0x85BFC84
	|-RingBuffer<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEBD4 Offset: 0x85BEBD4 VA: 0x85BEBD4
	|-RingBuffer<Vector3>..ctor
	|
	|-RVA: 0x85BFD04 Offset: 0x85BFD04 VA: 0x85BFD04
	|-RingBuffer<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity, bool overflow) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEC70 Offset: 0x85BEC70 VA: 0x85BEC70
	|-RingBuffer<Vector3>..ctor
	|
	|-RVA: 0x85BFD94 Offset: 0x85BFD94 VA: 0x85BFD94
	|-RingBuffer<__Il2CppFullySharedGenericType>..ctor
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BECF4 Offset: 0x85BECF4 VA: 0x85BECF4
	|-RingBuffer<Vector3>.GetEnumerator
	|
	|-RVA: 0x85BFE18 Offset: 0x85BFE18 VA: 0x85BFE18
	|-RingBuffer<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEDCC Offset: 0x85BEDCC VA: 0x85BEDCC
	|-RingBuffer<Vector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x85BFF4C Offset: 0x85BFF4C VA: 0x85BFF4C
	|-RingBuffer<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEE0C Offset: 0x85BEE0C VA: 0x85BEE0C
	|-RingBuffer<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x85BFFC8 Offset: 0x85BFFC8 VA: 0x85BFFC8
	|-RingBuffer<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEE4C Offset: 0x85BEE4C VA: 0x85BEE4C
	|-RingBuffer<Vector3>.get_Count
	|
	|-RVA: 0x85C0044 Offset: 0x85C0044 VA: 0x85C0044
	|-RingBuffer<__Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public bool get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEE54 Offset: 0x85BEE54 VA: 0x85BEE54
	|-RingBuffer<Vector3>.get_IsReadOnly
	|
	|-RVA: 0x85C004C Offset: 0x85C004C VA: 0x85C004C
	|-RingBuffer<__Il2CppFullySharedGenericType>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEE5C Offset: 0x85BEE5C VA: 0x85BEE5C
	|-RingBuffer<Vector3>.Add
	|
	|-RVA: 0x85C0054 Offset: 0x85C0054 VA: 0x85C0054
	|-RingBuffer<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BEEC4 Offset: 0x85BEEC4 VA: 0x85BEEC4
	|-RingBuffer<Vector3>.Contains
	|
	|-RVA: 0x85C01F4 Offset: 0x85C01F4 VA: 0x85C01F4
	|-RingBuffer<__Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BF01C Offset: 0x85BF01C VA: 0x85BF01C
	|-RingBuffer<Vector3>.Clear
	|
	|-RVA: 0x85C04F4 Offset: 0x85C04F4 VA: 0x85C04F4
	|-RingBuffer<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BF0AC Offset: 0x85BF0AC VA: 0x85BF0AC
	|-RingBuffer<Vector3>.CopyTo
	|
	|-RVA: 0x85C06C0 Offset: 0x85C06C0 VA: 0x85C06C0
	|-RingBuffer<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BF1A4 Offset: 0x85BF1A4 VA: 0x85BF1A4
	|-RingBuffer<Vector3>.Remove
	|
	|-RVA: 0x85C0928 Offset: 0x85C0928 VA: 0x85C0928
	|-RingBuffer<__Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public object get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BF490 Offset: 0x85BF490 VA: 0x85BF490
	|-RingBuffer<Vector3>.get_SyncRoot
	|
	|-RVA: 0x85C0EB8 Offset: 0x85C0EB8 VA: 0x85C0EB8
	|-RingBuffer<__Il2CppFullySharedGenericType>.get_SyncRoot
	*/

	// RVA: -1 Offset: -1 Slot: 16
	public bool get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BF494 Offset: 0x85BF494 VA: 0x85BF494
	|-RingBuffer<Vector3>.get_IsSynchronized
	|
	|-RVA: 0x85C0EBC Offset: 0x85C0EBC VA: 0x85C0EBC
	|-RingBuffer<__Il2CppFullySharedGenericType>.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private void System.Collections.ICollection.CopyTo(Array array, int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85BF49C Offset: 0x85BF49C VA: 0x85BF49C
	|-RingBuffer<Vector3>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x85C0EC4 Offset: 0x85C0EC4 VA: 0x85C0EC4
	|-RingBuffer<__Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetEnumerator>d__17<T> : IEnumerator<T>, IEnumerator, IDisposable // TypeDefIndex: 38701
{

	// Fields
	private int <>1__state; // 0x0
	private T <>2__current; // 0x0
	public RingBuffer<T> <>4__this; // 0x0
	private int <_index>5__2; // 0x0
	private int <i>5__3; // 0x0

	// Properties
	private T System.Collections.Generic.IEnumerator<T>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4BFB0 Offset: 0x7B4BFB0 VA: 0x7B4BFB0
	|-RingBuffer.<GetEnumerator>d__17<Vector3>..ctor
	|
	|-RVA: 0x7B4C190 Offset: 0x7B4C190 VA: 0x7B4C190
	|-RingBuffer.<GetEnumerator>d__17<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4BFDC Offset: 0x7B4BFDC VA: 0x7B4BFDC
	|-RingBuffer.<GetEnumerator>d__17<Vector3>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4C210 Offset: 0x7B4C210 VA: 0x7B4C210
	|-RingBuffer.<GetEnumerator>d__17<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4BFE0 Offset: 0x7B4BFE0 VA: 0x7B4BFE0
	|-RingBuffer.<GetEnumerator>d__17<Vector3>.MoveNext
	|
	|-RVA: 0x7B4C214 Offset: 0x7B4C214 VA: 0x7B4C214
	|-RingBuffer.<GetEnumerator>d__17<__Il2CppFullySharedGenericType>.MoveNext
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private T System.Collections.Generic.IEnumerator<T>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4C0F4 Offset: 0x7B4C0F4 VA: 0x7B4C0F4
	|-RingBuffer.<GetEnumerator>d__17<Vector3>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4C72C Offset: 0x7B4C72C VA: 0x7B4C72C
	|-RingBuffer.<GetEnumerator>d__17<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<T>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4C100 Offset: 0x7B4C100 VA: 0x7B4C100
	|-RingBuffer.<GetEnumerator>d__17<Vector3>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4C7B8 Offset: 0x7B4C7B8 VA: 0x7B4C7B8
	|-RingBuffer.<GetEnumerator>d__17<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4C138 Offset: 0x7B4C138 VA: 0x7B4C138
	|-RingBuffer.<GetEnumerator>d__17<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4C7F0 Offset: 0x7B4C7F0 VA: 0x7B4C7F0
	|-RingBuffer.<GetEnumerator>d__17<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/
}
