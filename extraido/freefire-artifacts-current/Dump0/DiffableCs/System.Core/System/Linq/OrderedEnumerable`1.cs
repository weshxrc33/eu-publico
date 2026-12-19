// Dll : System.Core.dll
// Namespace: System.Linq
internal abstract class OrderedEnumerable<TElement> : IOrderedEnumerable<TElement>, IEnumerable<TElement>, IEnumerable // TypeDefIndex: 43892
{

	// Fields
	internal IEnumerable<TElement> source; // 0x0

	// Methods

	[IteratorStateMachine]
	// RVA: -1 Offset: -1 Slot: 5
	public IEnumerator<TElement> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84ABC90 Offset: 0x84ABC90 VA: 0x84ABC90
	|-OrderedEnumerable<KeyValuePair<object, object>>.GetEnumerator
	|
	|-RVA: 0x84ABDB0 Offset: 0x84ABDB0 VA: 0x84ABDB0
	|-OrderedEnumerable<KeyValuePair<uint, bool>>.GetEnumerator
	|
	|-RVA: 0x84ABED0 Offset: 0x84ABED0 VA: 0x84ABED0
	|-OrderedEnumerable<byte>.GetEnumerator
	|
	|-RVA: 0x84ABFF0 Offset: 0x84ABFF0 VA: 0x84ABFF0
	|-OrderedEnumerable<object>.GetEnumerator
	|
	|-RVA: 0x84AC110 Offset: 0x84AC110 VA: 0x84AC110
	|-OrderedEnumerable<float>.GetEnumerator
	|
	|-RVA: 0x84AC230 Offset: 0x84AC230 VA: 0x84AC230
	|-OrderedEnumerable<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	//  Slot: 7
	internal abstract EnumerableSorter<TElement> GetEnumerableSorter(EnumerableSorter<TElement> next);
	/* GenericInstMethod :
	|
	|-RVA: 0x0 Offset: 0x0
	|-OrderedEnumerable<__Il2CppFullySharedGenericType>.GetEnumerableSorter
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84ABD68 Offset: 0x84ABD68 VA: 0x84ABD68
	|-OrderedEnumerable<KeyValuePair<object, object>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84ABE88 Offset: 0x84ABE88 VA: 0x84ABE88
	|-OrderedEnumerable<KeyValuePair<uint, bool>>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84ABFA8 Offset: 0x84ABFA8 VA: 0x84ABFA8
	|-OrderedEnumerable<byte>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84AC0C8 Offset: 0x84AC0C8 VA: 0x84AC0C8
	|-OrderedEnumerable<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84AC1E8 Offset: 0x84AC1E8 VA: 0x84AC1E8
	|-OrderedEnumerable<float>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x84AC364 Offset: 0x84AC364 VA: 0x84AC364
	|-OrderedEnumerable<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IOrderedEnumerable<TElement> System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<TKey>(Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x784BF88 Offset: 0x784BF88 VA: 0x784BF88
	|-OrderedEnumerable<object>.System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<uint>
	|
	|-RVA: 0x784C090 Offset: 0x784C090 VA: 0x784C090
	|-OrderedEnumerable<__Il2CppFullySharedGenericType>.System.Linq.IOrderedEnumerable<TElement>.CreateOrderedEnumerable<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	protected void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84ABDA8 Offset: 0x84ABDA8 VA: 0x84ABDA8
	|-OrderedEnumerable<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x84ABEC8 Offset: 0x84ABEC8 VA: 0x84ABEC8
	|-OrderedEnumerable<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x84ABFE8 Offset: 0x84ABFE8 VA: 0x84ABFE8
	|-OrderedEnumerable<byte>..ctor
	|
	|-RVA: 0x84AC108 Offset: 0x84AC108 VA: 0x84AC108
	|-OrderedEnumerable<object>..ctor
	|
	|-RVA: 0x84AC228 Offset: 0x84AC228 VA: 0x84AC228
	|-OrderedEnumerable<float>..ctor
	|
	|-RVA: 0x84AC3E0 Offset: 0x84AC3E0 VA: 0x84AC3E0
	|-OrderedEnumerable<__Il2CppFullySharedGenericType>..ctor
	*/
}

// Dll : System.Core.dll
// Namespace: 
[CompilerGenerated]
private sealed class <GetEnumerator>d__1<TElement> : IEnumerator<TElement>, IDisposable, IEnumerator // TypeDefIndex: 43891
{

	// Fields
	private int <>1__state; // 0x0
	private TElement <>2__current; // 0x0
	public OrderedEnumerable<TElement> <>4__this; // 0x0
	private Buffer<TElement> <buffer>5__2; // 0x0
	private int[] <map>5__3; // 0x0
	private int <i>5__4; // 0x0

	// Properties
	private TElement System.Collections.Generic.IEnumerator<TElement>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: -1 Offset: -1
	public void .ctor(int <>1__state) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4AA54 Offset: 0x7B4AA54 VA: 0x7B4AA54
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<object, object>>..ctor
	|
	|-RVA: 0x7B4ACE4 Offset: 0x7B4ACE4 VA: 0x7B4ACE4
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<uint, bool>>..ctor
	|
	|-RVA: 0x7B4AF64 Offset: 0x7B4AF64 VA: 0x7B4AF64
	|-OrderedEnumerable.<GetEnumerator>d__1<byte>..ctor
	|
	|-RVA: 0x7B4B1E4 Offset: 0x7B4B1E4 VA: 0x7B4B1E4
	|-OrderedEnumerable.<GetEnumerator>d__1<object>..ctor
	|
	|-RVA: 0x7B4B424 Offset: 0x7B4B424 VA: 0x7B4B424
	|-OrderedEnumerable.<GetEnumerator>d__1<float>..ctor
	|
	|-RVA: 0x7B4B6A4 Offset: 0x7B4B6A4 VA: 0x7B4B6A4
	|-OrderedEnumerable.<GetEnumerator>d__1<__Il2CppFullySharedGenericType>..ctor
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 5
	private void System.IDisposable.Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4AA80 Offset: 0x7B4AA80 VA: 0x7B4AA80
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<object, object>>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4AD10 Offset: 0x7B4AD10 VA: 0x7B4AD10
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<uint, bool>>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4AF90 Offset: 0x7B4AF90 VA: 0x7B4AF90
	|-OrderedEnumerable.<GetEnumerator>d__1<byte>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4B210 Offset: 0x7B4B210 VA: 0x7B4B210
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4B450 Offset: 0x7B4B450 VA: 0x7B4B450
	|-OrderedEnumerable.<GetEnumerator>d__1<float>.System.IDisposable.Dispose
	|
	|-RVA: 0x7B4B724 Offset: 0x7B4B724 VA: 0x7B4B724
	|-OrderedEnumerable.<GetEnumerator>d__1<__Il2CppFullySharedGenericType>.System.IDisposable.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4AA84 Offset: 0x7B4AA84 VA: 0x7B4AA84
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<object, object>>.MoveNext
	|
	|-RVA: 0x7B4AD14 Offset: 0x7B4AD14 VA: 0x7B4AD14
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<uint, bool>>.MoveNext
	|
	|-RVA: 0x7B4AF94 Offset: 0x7B4AF94 VA: 0x7B4AF94
	|-OrderedEnumerable.<GetEnumerator>d__1<byte>.MoveNext
	|
	|-RVA: 0x7B4B214 Offset: 0x7B4B214 VA: 0x7B4B214
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.MoveNext
	|
	|-RVA: 0x7B4B454 Offset: 0x7B4B454 VA: 0x7B4B454
	|-OrderedEnumerable.<GetEnumerator>d__1<float>.MoveNext
	|
	|-RVA: 0x7B4B728 Offset: 0x7B4B728 VA: 0x7B4B728
	|-OrderedEnumerable.<GetEnumerator>d__1<__Il2CppFullySharedGenericType>.MoveNext
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 4
	private TElement System.Collections.Generic.IEnumerator<TElement>.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4AC50 Offset: 0x7B4AC50 VA: 0x7B4AC50
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<object, object>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x7B4AED4 Offset: 0x7B4AED4 VA: 0x7B4AED4
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<uint, bool>>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x7B4B154 Offset: 0x7B4B154 VA: 0x7B4B154
	|-OrderedEnumerable.<GetEnumerator>d__1<byte>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x7B4B3DC Offset: 0x7B4B3DC VA: 0x7B4B3DC
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x7B4B614 Offset: 0x7B4B614 VA: 0x7B4B614
	|-OrderedEnumerable.<GetEnumerator>d__1<float>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	|
	|-RVA: 0x7B4BDE8 Offset: 0x7B4BDE8 VA: 0x7B4BDE8
	|-OrderedEnumerable.<GetEnumerator>d__1<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerator<TElement>.get_Current
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4AC5C Offset: 0x7B4AC5C VA: 0x7B4AC5C
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<object, object>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4AEDC Offset: 0x7B4AEDC VA: 0x7B4AEDC
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<uint, bool>>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4B15C Offset: 0x7B4B15C VA: 0x7B4B15C
	|-OrderedEnumerable.<GetEnumerator>d__1<byte>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4B3E4 Offset: 0x7B4B3E4 VA: 0x7B4B3E4
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4B61C Offset: 0x7B4B61C VA: 0x7B4B61C
	|-OrderedEnumerable.<GetEnumerator>d__1<float>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7B4BE74 Offset: 0x7B4BE74 VA: 0x7B4BE74
	|-OrderedEnumerable.<GetEnumerator>d__1<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/

	[DebuggerHidden]
	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B4AC94 Offset: 0x7B4AC94 VA: 0x7B4AC94
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<object, object>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4AF14 Offset: 0x7B4AF14 VA: 0x7B4AF14
	|-OrderedEnumerable.<GetEnumerator>d__1<KeyValuePair<uint, bool>>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4B194 Offset: 0x7B4B194 VA: 0x7B4B194
	|-OrderedEnumerable.<GetEnumerator>d__1<byte>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4B41C Offset: 0x7B4B41C VA: 0x7B4B41C
	|-OrderedEnumerable.<GetEnumerator>d__1<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4B654 Offset: 0x7B4B654 VA: 0x7B4B654
	|-OrderedEnumerable.<GetEnumerator>d__1<float>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7B4BEAC Offset: 0x7B4BEAC VA: 0x7B4BEAC
	|-OrderedEnumerable.<GetEnumerator>d__1<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/
}
