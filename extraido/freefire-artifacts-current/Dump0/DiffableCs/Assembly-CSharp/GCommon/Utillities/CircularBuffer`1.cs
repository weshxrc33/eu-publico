// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Utillities
[DefaultMember("Item")]
public class CircularBuffer<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 39485
{

	// Fields
	private T[] m_Buffer; // 0x0
	private int m_Position; // 0x0
	private long m_Version; // 0x0
	[CompilerGenerated]
	private int <Capacity>k__BackingField; // 0x0
	[CompilerGenerated]
	private int <Count>k__BackingField; // 0x0

	// Properties
	public T Item { get; set; }
	public int Capacity { get; set; }
	public int Count { get; set; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836BB74 Offset: 0x836BB74 VA: 0x836BB74
	|-CircularBuffer<object>..ctor
	|
	|-RVA: 0x836CC6C Offset: 0x836CC6C VA: 0x836CC6C
	|-CircularBuffer<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836BC80 Offset: 0x836BC80 VA: 0x836BC80
	|-CircularBuffer<object>.get_Item
	|
	|-RVA: 0x836CD90 Offset: 0x836CD90 VA: 0x836CD90
	|-CircularBuffer<__Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836BD84 Offset: 0x836BD84 VA: 0x836BD84
	|-CircularBuffer<object>.set_Item
	|
	|-RVA: 0x836CF68 Offset: 0x836CF68 VA: 0x836CF68
	|-CircularBuffer<__Il2CppFullySharedGenericType>.set_Item
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public int get_Capacity() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836BDDC Offset: 0x836BDDC VA: 0x836BDDC
	|-CircularBuffer<object>.get_Capacity
	|
	|-RVA: 0x836D11C Offset: 0x836D11C VA: 0x836D11C
	|-CircularBuffer<__Il2CppFullySharedGenericType>.get_Capacity
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void set_Capacity(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836BDE4 Offset: 0x836BDE4 VA: 0x836BDE4
	|-CircularBuffer<object>.set_Capacity
	|
	|-RVA: 0x836D124 Offset: 0x836D124 VA: 0x836D124
	|-CircularBuffer<__Il2CppFullySharedGenericType>.set_Capacity
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1 Slot: 9
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836BDEC Offset: 0x836BDEC VA: 0x836BDEC
	|-CircularBuffer<object>.get_Count
	|
	|-RVA: 0x836D12C Offset: 0x836D12C VA: 0x836D12C
	|-CircularBuffer<__Il2CppFullySharedGenericType>.get_Count
	*/

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	private void set_Count(int value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836BDF4 Offset: 0x836BDF4 VA: 0x836BDF4
	|-CircularBuffer<object>.set_Count
	|
	|-RVA: 0x836D134 Offset: 0x836D134 VA: 0x836D134
	|-CircularBuffer<__Il2CppFullySharedGenericType>.set_Count
	*/

	// RVA: -1 Offset: -1 Slot: 11
	public void Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836BDFC Offset: 0x836BDFC VA: 0x836BDFC
	|-CircularBuffer<object>.Add
	|
	|-RVA: 0x836D13C Offset: 0x836D13C VA: 0x836D13C
	|-CircularBuffer<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	public T Add() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836BF30 Offset: 0x836BF30 VA: 0x836BF30
	|-CircularBuffer<object>.Add
	|
	|-RVA: 0x836D49C Offset: 0x836D49C VA: 0x836D49C
	|-CircularBuffer<__Il2CppFullySharedGenericType>.Add
	*/

	// RVA: -1 Offset: -1
	public void Init(Type type) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836C044 Offset: 0x836C044 VA: 0x836C044
	|-CircularBuffer<object>.Init
	|
	|-RVA: 0x836D6E4 Offset: 0x836D6E4 VA: 0x836D6E4
	|-CircularBuffer<__Il2CppFullySharedGenericType>.Init
	*/

	// RVA: -1 Offset: -1 Slot: 12
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836C188 Offset: 0x836C188 VA: 0x836C188
	|-CircularBuffer<object>.Clear
	|
	|-RVA: 0x836D924 Offset: 0x836D924 VA: 0x836D924
	|-CircularBuffer<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public bool Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836C250 Offset: 0x836C250 VA: 0x836C250
	|-CircularBuffer<object>.Contains
	|
	|-RVA: 0x836DB4C Offset: 0x836DB4C VA: 0x836DB4C
	|-CircularBuffer<__Il2CppFullySharedGenericType>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836C2A4 Offset: 0x836C2A4 VA: 0x836C2A4
	|-CircularBuffer<object>.CopyTo
	|
	|-RVA: 0x836DCF8 Offset: 0x836DCF8 VA: 0x836DCF8
	|-CircularBuffer<__Il2CppFullySharedGenericType>.CopyTo
	*/

	[IteratorStateMachine]
	// RVA: -1 Offset: -1 Slot: 16
	public IEnumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836C3DC Offset: 0x836C3DC VA: 0x836C3DC
	|-CircularBuffer<object>.GetEnumerator
	|
	|-RVA: 0x836DFE0 Offset: 0x836DFE0 VA: 0x836DFE0
	|-CircularBuffer<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public int IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836C4B4 Offset: 0x836C4B4 VA: 0x836C4B4
	|-CircularBuffer<object>.IndexOf
	|
	|-RVA: 0x836E114 Offset: 0x836E114 VA: 0x836E114
	|-CircularBuffer<__Il2CppFullySharedGenericType>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	public void Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836C5D4 Offset: 0x836C5D4 VA: 0x836C5D4
	|-CircularBuffer<object>.Insert
	|
	|-RVA: 0x836E5E0 Offset: 0x836E5E0 VA: 0x836E5E0
	|-CircularBuffer<__Il2CppFullySharedGenericType>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 15
	public bool Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836C92C Offset: 0x836C92C VA: 0x836C92C
	|-CircularBuffer<object>.Remove
	|
	|-RVA: 0x836EE1C Offset: 0x836EE1C VA: 0x836EE1C
	|-CircularBuffer<__Il2CppFullySharedGenericType>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836C9BC Offset: 0x836C9BC VA: 0x836C9BC
	|-CircularBuffer<object>.RemoveAt
	|
	|-RVA: 0x836F024 Offset: 0x836F024 VA: 0x836F024
	|-CircularBuffer<__Il2CppFullySharedGenericType>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836CC24 Offset: 0x836CC24 VA: 0x836CC24
	|-CircularBuffer<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x836F5DC Offset: 0x836F5DC VA: 0x836F5DC
	|-CircularBuffer<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x836CC2C Offset: 0x836CC2C VA: 0x836CC2C
	|-CircularBuffer<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x836F5E4 Offset: 0x836F5E4 VA: 0x836F5E4
	|-CircularBuffer<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetEnumerator>d__21<T> : IEnumerator<T>, IEnumerator, IDisposable // TypeDefIndex: 39484
{

	// Fields
	private int <>1__state; // 0x0
	private T <>2__current; // 0x0
	public CircularBuffer<T> <>4__this; // 0x0
	private long <version>5__2; // 0x0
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
	|-RVA: 0x7B4C8F4 Offset: 0x7B4C8F4 VA: 0x7B4C8F4
	|-CircularBuffer.<GetEnumerator>d__21<object>..ctor
	|
	|-RVA: 0x7B4CAB4 Offset: 0x7B4CAB4 VA: 0x7B4CAB4
	|-CircularBuffer.<GetEnumerator>d__21<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4C920 Offset: 0x7B4C920 VA: 0x7B4C920
	|-CircularBuffer.<GetEnumerator>d__21<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4CB34 Offset: 0x7B4CB34 VA: 0x7B4CB34
	|-CircularBuffer.<GetEnumerator>d__21<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4C924 Offset: 0x7B4C924 VA: 0x7B4C924
	|-CircularBuffer.<GetEnumerator>d__21<object>.MoveNext
	|
	|-RVA: 0x7B4CB38 Offset: 0x7B4CB38 VA: 0x7B4CB38
	|-CircularBuffer.<GetEnumerator>d__21<__Il2CppFullySharedGenericType>.MoveNext
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private T System.Collections.Generic.IEnumerator<T>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4CA6C Offset: 0x7B4CA6C VA: 0x7B4CA6C
	|-CircularBuffer.<GetEnumerator>d__21<object>.System.Collections.Generic.IEnumerator<T>.get_Current
	|
	|-RVA: 0x7B4D060 Offset: 0x7B4D060 VA: 0x7B4D060
	|-CircularBuffer.<GetEnumerator>d__21<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<T>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4CA74 Offset: 0x7B4CA74 VA: 0x7B4CA74
	|-CircularBuffer.<GetEnumerator>d__21<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4D0EC Offset: 0x7B4D0EC VA: 0x7B4D0EC
	|-CircularBuffer.<GetEnumerator>d__21<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4CAAC Offset: 0x7B4CAAC VA: 0x7B4CAAC
	|-CircularBuffer.<GetEnumerator>d__21<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4D124 Offset: 0x7B4D124 VA: 0x7B4D124
	|-CircularBuffer.<GetEnumerator>d__21<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/
}
