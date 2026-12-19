// Dll : mscorlib.dll
// Namespace: System
[DefaultMember("Item")]
[IsReadOnly]
[Serializable]
public struct ArraySegment<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable, IReadOnlyList<T>, IReadOnlyCollection<T> // TypeDefIndex: 39948
{

	// Fields
	[CompilerGenerated]
	private static readonly ArraySegment<T> <Empty>k__BackingField; // 0x0
	private readonly T[] _array; // 0x0
	private readonly int _offset; // 0x0
	private readonly int _count; // 0x0

	// Properties
	public static ArraySegment<T> Empty { get; }
	public T[] Array { get; }
	public int Offset { get; }
	public int Count { get; }
	private T System.Collections.Generic.IList<T>.Item { get; set; }
	private T System.Collections.Generic.IReadOnlyList<T>.Item { get; }
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }

	// Methods

	[CompilerGenerated]
	// RVA: -1 Offset: -1
	public static ArraySegment<T> get_Empty() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F300 Offset: 0x7B7F300 VA: 0x7B7F300
	|-ArraySegment<byte>.get_Empty
	|
	|-RVA: 0x7B807D4 Offset: 0x7B807D4 VA: 0x7B807D4
	|-ArraySegment<__Il2CppFullySharedGenericType>.get_Empty
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F40C Offset: 0x7B7F40C VA: 0x7B7F40C
	|-ArraySegment<byte>..ctor
	|
	|-RVA: 0x7B808E0 Offset: 0x7B808E0 VA: 0x7B808E0
	|-ArraySegment<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T[] array, int offset, int count) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F4BC Offset: 0x7B7F4BC VA: 0x7B7F4BC
	|-ArraySegment<byte>..ctor
	|
	|-RVA: 0x7B80990 Offset: 0x7B80990 VA: 0x7B80990
	|-ArraySegment<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public T[] get_Array() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F594 Offset: 0x7B7F594 VA: 0x7B7F594
	|-ArraySegment<byte>.get_Array
	|
	|-RVA: 0x7B80A68 Offset: 0x7B80A68 VA: 0x7B80A68
	|-ArraySegment<__Il2CppFullySharedGenericType>.get_Array
	*/

	// RVA: -1 Offset: -1
	public int get_Offset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F5A4 Offset: 0x7B7F5A4 VA: 0x7B7F5A4
	|-ArraySegment<byte>.get_Offset
	|
	|-RVA: 0x7B80A78 Offset: 0x7B80A78 VA: 0x7B80A78
	|-ArraySegment<__Il2CppFullySharedGenericType>.get_Offset
	*/

	// RVA: -1 Offset: -1 Slot: 19
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F5B4 Offset: 0x7B7F5B4 VA: 0x7B7F5B4
	|-ArraySegment<byte>.get_Count
	|
	|-RVA: 0x7B80A88 Offset: 0x7B80A88 VA: 0x7B80A88
	|-ArraySegment<__Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1
	public ArraySegment.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F5C4 Offset: 0x7B7F5C4 VA: 0x7B7F5C4
	|-ArraySegment<byte>.GetEnumerator
	|
	|-RVA: 0x7B80A98 Offset: 0x7B80A98 VA: 0x7B80A98
	|-ArraySegment<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F72C Offset: 0x7B7F72C VA: 0x7B7F72C
	|-ArraySegment<byte>.GetHashCode
	|
	|-RVA: 0x7B80C1C Offset: 0x7B80C1C VA: 0x7B80C1C
	|-ArraySegment<__Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 14
	public void CopyTo(T[] destination, int destinationIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F7EC Offset: 0x7B7F7EC VA: 0x7B7F7EC
	|-ArraySegment<byte>.CopyTo
	|
	|-RVA: 0x7B80CDC Offset: 0x7B80CDC VA: 0x7B80CDC
	|-ArraySegment<__Il2CppFullySharedGenericType>.CopyTo
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7F910 Offset: 0x7B7F910 VA: 0x7B7F910
	|-ArraySegment<byte>.Equals
	|
	|-RVA: 0x7B80E40 Offset: 0x7B80E40 VA: 0x7B80E40
	|-ArraySegment<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1
	public bool Equals(ArraySegment<T> obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7FB4C Offset: 0x7B7FB4C VA: 0x7B7FB4C
	|-ArraySegment<byte>.Equals
	|
	|-RVA: 0x7B810B0 Offset: 0x7B810B0 VA: 0x7B810B0
	|-ArraySegment<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private T System.Collections.Generic.IList<T>.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7FBB4 Offset: 0x7B7FBB4 VA: 0x7B7FBB4
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.get_Item
	|
	|-RVA: 0x7B81118 Offset: 0x7B81118 VA: 0x7B81118
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.IList<T>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private void System.Collections.Generic.IList<T>.set_Item(int index, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7FD00 Offset: 0x7B7FD00 VA: 0x7B7FD00
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.set_Item
	|
	|-RVA: 0x7B81320 Offset: 0x7B81320 VA: 0x7B81320
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.IList<T>.set_Item
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.Generic.IList<T>.IndexOf(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B7FE58 Offset: 0x7B7FE58 VA: 0x7B7FE58
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.IndexOf
	|
	|-RVA: 0x7B81658 Offset: 0x7B81658 VA: 0x7B81658
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.IList<T>.IndexOf
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private void System.Collections.Generic.IList<T>.Insert(int index, T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B80004 Offset: 0x7B80004 VA: 0x7B80004
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.Insert
	|
	|-RVA: 0x7B819C4 Offset: 0x7B819C4 VA: 0x7B819C4
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.IList<T>.Insert
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.Generic.IList<T>.RemoveAt(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B80014 Offset: 0x7B80014 VA: 0x7B80014
	|-ArraySegment<byte>.System.Collections.Generic.IList<T>.RemoveAt
	|
	|-RVA: 0x7B819D4 Offset: 0x7B819D4 VA: 0x7B819D4
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.IList<T>.RemoveAt
	*/

	// RVA: -1 Offset: -1 Slot: 18
	private T System.Collections.Generic.IReadOnlyList<T>.get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B80024 Offset: 0x7B80024 VA: 0x7B80024
	|-ArraySegment<byte>.System.Collections.Generic.IReadOnlyList<T>.get_Item
	|
	|-RVA: 0x7B819E4 Offset: 0x7B819E4 VA: 0x7B819E4
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.IReadOnlyList<T>.get_Item
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B80170 Offset: 0x7B80170 VA: 0x7B80170
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x7B81BEC Offset: 0x7B81BEC VA: 0x7B81BEC
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private void System.Collections.Generic.ICollection<T>.Add(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B80180 Offset: 0x7B80180 VA: 0x7B80180
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.Add
	|
	|-RVA: 0x7B81BFC Offset: 0x7B81BFC VA: 0x7B81BFC
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Add
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private void System.Collections.Generic.ICollection<T>.Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B80190 Offset: 0x7B80190 VA: 0x7B80190
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.Clear
	|
	|-RVA: 0x7B81C0C Offset: 0x7B81C0C VA: 0x7B81C0C
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 13
	private bool System.Collections.Generic.ICollection<T>.Contains(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B801A0 Offset: 0x7B801A0 VA: 0x7B801A0
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.Contains
	|
	|-RVA: 0x7B81C1C Offset: 0x7B81C1C VA: 0x7B81C1C
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Contains
	*/

	// RVA: -1 Offset: -1 Slot: 15
	private bool System.Collections.Generic.ICollection<T>.Remove(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B8031C Offset: 0x7B8031C VA: 0x7B8031C
	|-ArraySegment<byte>.System.Collections.Generic.ICollection<T>.Remove
	|
	|-RVA: 0x7B81F68 Offset: 0x7B81F68 VA: 0x7B81F68
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.Remove
	*/

	// RVA: -1 Offset: -1 Slot: 16
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B80354 Offset: 0x7B80354 VA: 0x7B80354
	|-ArraySegment<byte>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x7B81FA0 Offset: 0x7B81FA0 VA: 0x7B81FA0
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 17
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B80494 Offset: 0x7B80494 VA: 0x7B80494
	|-ArraySegment<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x7B82130 Offset: 0x7B82130 VA: 0x7B82130
	|-ArraySegment<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	private void ThrowInvalidOperationIfDefault() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B805D4 Offset: 0x7B805D4 VA: 0x7B805D4
	|-ArraySegment<byte>.ThrowInvalidOperationIfDefault
	|
	|-RVA: 0x7B822C0 Offset: 0x7B822C0 VA: 0x7B822C0
	|-ArraySegment<__Il2CppFullySharedGenericType>.ThrowInvalidOperationIfDefault
	*/

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B80604 Offset: 0x7B80604 VA: 0x7B80604
	|-ArraySegment<byte>..cctor
	|
	|-RVA: 0x7B822F0 Offset: 0x7B822F0 VA: 0x7B822F0
	|-ArraySegment<__Il2CppFullySharedGenericType>..cctor
	*/
}

// Dll : mscorlib.dll
// Namespace: 
public struct Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 39947
{

	// Fields
	private readonly T[] _array; // 0x0
	private readonly int _start; // 0x0
	private readonly int _end; // 0x0
	private int _current; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(ArraySegment<T> arraySegment) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EDFF6C Offset: 0x7EDFF6C VA: 0x7EDFF6C
	|-ArraySegment.Enumerator<byte>..ctor
	|
	|-RVA: 0x7EFE9DC Offset: 0x7EFE9DC VA: 0x7EFE9DC
	|-ArraySegment.Enumerator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE019C Offset: 0x7EE019C VA: 0x7EE019C
	|-ArraySegment.Enumerator<byte>.MoveNext
	|
	|-RVA: 0x7EFED9C Offset: 0x7EFED9C VA: 0x7EFED9C
	|-ArraySegment.Enumerator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE01EC Offset: 0x7EE01EC VA: 0x7EE01EC
	|-ArraySegment.Enumerator<byte>.get_Current
	|
	|-RVA: 0x7EFEDEC Offset: 0x7EFEDEC VA: 0x7EFEDEC
	|-ArraySegment.Enumerator<__Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE02F4 Offset: 0x7EE02F4 VA: 0x7EE02F4
	|-ArraySegment.Enumerator<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFEEE8 Offset: 0x7EFEEE8 VA: 0x7EFEEE8
	|-ArraySegment.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE0430 Offset: 0x7EE0430 VA: 0x7EE0430
	|-ArraySegment.Enumerator<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EFF074 Offset: 0x7EFF074 VA: 0x7EFF074
	|-ArraySegment.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE0450 Offset: 0x7EE0450 VA: 0x7EE0450
	|-ArraySegment.Enumerator<byte>.Dispose
	|
	|-RVA: 0x7EFF094 Offset: 0x7EFF094 VA: 0x7EFF094
	|-ArraySegment.Enumerator<__Il2CppFullySharedGenericType>.Dispose
	*/
}
