// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
internal sealed class LowLevelListWithIList<T> : LowLevelList<T>, IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable // TypeDefIndex: 41392
{

	// Properties
	private bool System.Collections.Generic.ICollection<T>.IsReadOnly { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841667C Offset: 0x841667C VA: 0x841667C
	|-LowLevelListWithIList<object>..ctor
	|
	|-RVA: 0x8416928 Offset: 0x8416928 VA: 0x8416928
	|-LowLevelListWithIList<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8416738 Offset: 0x8416738 VA: 0x8416738
	|-LowLevelListWithIList<object>..ctor
	|
	|-RVA: 0x8416A0C Offset: 0x8416A0C VA: 0x8416A0C
	|-LowLevelListWithIList<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 21
	private bool System.Collections.Generic.ICollection<T>.get_IsReadOnly() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8416800 Offset: 0x8416800 VA: 0x8416800
	|-LowLevelListWithIList<object>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	|
	|-RVA: 0x8416AF8 Offset: 0x8416AF8 VA: 0x8416AF8
	|-LowLevelListWithIList<__Il2CppFullySharedGenericType>.System.Collections.Generic.ICollection<T>.get_IsReadOnly
	*/

	// RVA: -1 Offset: -1 Slot: 27
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8416808 Offset: 0x8416808 VA: 0x8416808
	|-LowLevelListWithIList<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8416B00 Offset: 0x8416B00 VA: 0x8416B00
	|-LowLevelListWithIList<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 28
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8416898 Offset: 0x8416898 VA: 0x8416898
	|-LowLevelListWithIList<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8416BF0 Offset: 0x8416BF0 VA: 0x8416BF0
	|-LowLevelListWithIList<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private struct Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 41391
{

	// Fields
	private LowLevelListWithIList<T> _list; // 0x0
	private int _index; // 0x0
	private int _version; // 0x0
	private T _current; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(LowLevelListWithIList<T> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EEDE28 Offset: 0x7EEDE28 VA: 0x7EEDE28
	|-LowLevelListWithIList.Enumerator<object>..ctor
	|
	|-RVA: 0x7F0320C Offset: 0x7F0320C VA: 0x7F0320C
	|-LowLevelListWithIList.Enumerator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EEDEB8 Offset: 0x7EEDEB8 VA: 0x7EEDEB8
	|-LowLevelListWithIList.Enumerator<object>.Dispose
	|
	|-RVA: 0x7F0341C Offset: 0x7F0341C VA: 0x7F0341C
	|-LowLevelListWithIList.Enumerator<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EEDEC0 Offset: 0x7EEDEC0 VA: 0x7EEDEC0
	|-LowLevelListWithIList.Enumerator<object>.MoveNext
	|
	|-RVA: 0x7F03424 Offset: 0x7F03424 VA: 0x7F03424
	|-LowLevelListWithIList.Enumerator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1
	private bool MoveNextRare() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EEDFF4 Offset: 0x7EEDFF4 VA: 0x7EEDFF4
	|-LowLevelListWithIList.Enumerator<object>.MoveNextRare
	|
	|-RVA: 0x7F03850 Offset: 0x7F03850 VA: 0x7F03850
	|-LowLevelListWithIList.Enumerator<__Il2CppFullySharedGenericType>.MoveNextRare
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EEE0DC Offset: 0x7EEE0DC VA: 0x7EEE0DC
	|-LowLevelListWithIList.Enumerator<object>.get_Current
	|
	|-RVA: 0x7F03AFC Offset: 0x7F03AFC VA: 0x7F03AFC
	|-LowLevelListWithIList.Enumerator<__Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EEE0EC Offset: 0x7EEE0EC VA: 0x7EEE0EC
	|-LowLevelListWithIList.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F03CB4 Offset: 0x7F03CB4 VA: 0x7F03CB4
	|-LowLevelListWithIList.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EEE1A8 Offset: 0x7EEE1A8 VA: 0x7EEE1A8
	|-LowLevelListWithIList.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F03F9C Offset: 0x7F03F9C VA: 0x7F03F9C
	|-LowLevelListWithIList.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/
}
