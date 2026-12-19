// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
public sealed class ConditionalWeakTable<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable // TypeDefIndex: 40945
{

	// Fields
	private const int INITIAL_SIZE = 13;
	private const float LOAD_FACTOR = 0.7;
	private const float COMPACT_FACTOR = 0.5;
	private const float EXPAND_FACTOR = 1.1;
	private Ephemeron[] data; // 0x0
	private object _lock; // 0x0
	private int size; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8730564 Offset: 0x8730564 VA: 0x8730564
	|-ConditionalWeakTable<object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 1
	protected override void Finalize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8730648 Offset: 0x8730648 VA: 0x8730648
	|-ConditionalWeakTable<object, object>.Finalize
	*/

	// RVA: -1 Offset: -1
	private void RehashWithoutResize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8730660 Offset: 0x8730660 VA: 0x8730660
	|-ConditionalWeakTable<object, object>.RehashWithoutResize
	*/

	// RVA: -1 Offset: -1
	private void RecomputeSize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8730894 Offset: 0x8730894 VA: 0x8730894
	|-ConditionalWeakTable<object, object>.RecomputeSize
	*/

	// RVA: -1 Offset: -1
	private void Rehash() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87308F0 Offset: 0x87308F0 VA: 0x87308F0
	|-ConditionalWeakTable<object, object>.Rehash
	*/

	// RVA: -1 Offset: -1
	public void Add(TKey key, TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8730CCC Offset: 0x8730CCC VA: 0x8730CCC
	|-ConditionalWeakTable<object, object>.Add
	*/

	// RVA: -1 Offset: -1
	public bool Remove(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8731060 Offset: 0x8731060 VA: 0x8731060
	|-ConditionalWeakTable<object, object>.Remove
	*/

	// RVA: -1 Offset: -1
	public bool TryGetValue(TKey key, out TValue value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87312F4 Offset: 0x87312F4 VA: 0x87312F4
	|-ConditionalWeakTable<object, object>.TryGetValue
	*/

	// RVA: -1 Offset: -1
	public TValue GetOrCreateValue(TKey key) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87315C0 Offset: 0x87315C0 VA: 0x87315C0
	|-ConditionalWeakTable<object, object>.GetOrCreateValue
	*/

	// RVA: -1 Offset: -1
	public TValue GetValue(TKey key, ConditionalWeakTable.CreateValueCallback<TKey, TValue> createValueCallback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x87318F0 Offset: 0x87318F0 VA: 0x87318F0
	|-ConditionalWeakTable<object, object>.GetValue
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<KeyValuePair<TKey, TValue>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8731B04 Offset: 0x8731B04 VA: 0x8731B04
	|-ConditionalWeakTable<object, object>.System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<TKey,TValue>>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8731D18 Offset: 0x8731D18 VA: 0x8731D18
	|-ConditionalWeakTable<object, object>.System.Collections.IEnumerable.GetEnumerator
	*/
}

// Dll : mscorlib.dll
// Namespace: 
public sealed class CreateValueCallback<TKey, TValue> : MulticastDelegate // TypeDefIndex: 40942
{

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(object object, IntPtr method) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x873B4AC Offset: 0x873B4AC VA: 0x873B4AC
	|-ConditionalWeakTable.CreateValueCallback<object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 13
	public virtual TValue Invoke(TKey key);
	/* GenericInstMethod :
	|
	|-RVA: 0x873B5D0 Offset: 0x873B5D0 VA: 0x873B5D0
	|-ConditionalWeakTable.CreateValueCallback<object, object>.Invoke
	*/
}

// Dll : mscorlib.dll
// Namespace: 
private sealed class Enumerator<TKey, TValue> : IEnumerator<KeyValuePair<TKey, TValue>>, IDisposable, IEnumerator // TypeDefIndex: 40943
{

	// Fields
	private ConditionalWeakTable<TKey, TValue> _table; // 0x0
	private int _currentIndex; // 0x0
	private KeyValuePair<TKey, TValue> _current; // 0x0

	// Properties
	public KeyValuePair<TKey, TValue> Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(ConditionalWeakTable<TKey, TValue> table) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5A1B0 Offset: 0x7F5A1B0 VA: 0x7F5A1B0
	|-ConditionalWeakTable.Enumerator<object, object>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 1
	protected override void Finalize() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5A1FC Offset: 0x7F5A1FC VA: 0x7F5A1FC
	|-ConditionalWeakTable.Enumerator<object, object>.Finalize
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5A34C Offset: 0x7F5A34C VA: 0x7F5A34C
	|-ConditionalWeakTable.Enumerator<object, object>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5A3DC Offset: 0x7F5A3DC VA: 0x7F5A3DC
	|-ConditionalWeakTable.Enumerator<object, object>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public KeyValuePair<TKey, TValue> get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5A6C8 Offset: 0x7F5A6C8 VA: 0x7F5A6C8
	|-ConditionalWeakTable.Enumerator<object, object>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5A708 Offset: 0x7F5A708 VA: 0x7F5A708
	|-ConditionalWeakTable.Enumerator<object, object>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7F5A7C0 Offset: 0x7F5A7C0 VA: 0x7F5A7C0
	|-ConditionalWeakTable.Enumerator<object, object>.Reset
	*/
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c<TKey, TValue> // TypeDefIndex: 40944
{

	// Fields
	public static readonly ConditionalWeakTable.<>c<TKey, TValue> <>9; // 0x0
	public static ConditionalWeakTable.CreateValueCallback<TKey, TValue> <>9__17_0; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	private static void .cctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B30A78 Offset: 0x7B30A78 VA: 0x7B30A78
	|-ConditionalWeakTable.<>c<object, object>..cctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B30C48 Offset: 0x7B30C48 VA: 0x7B30C48
	|-ConditionalWeakTable.<>c<object, object>..ctor
	*/

	// RVA: -1 Offset: -1
	internal TValue <GetOrCreateValue>b__17_0(TKey k) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B30C50 Offset: 0x7B30C50 VA: 0x7B30C50
	|-ConditionalWeakTable.<>c<object, object>.<GetOrCreateValue>b__17_0
	*/
}
