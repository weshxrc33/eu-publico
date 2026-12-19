// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[DebuggerTypeProxy]
[TypeForwardedFrom("System, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
[DebuggerDisplay(colliders = , value__ = , animTimes = , CheckHelicopter = , SHA256 = , )]
[Serializable]
public class Stack<T> : IEnumerable<T>, IEnumerable, ICollection, IReadOnlyCollection<T> // TypeDefIndex: 41388
{

	// Fields
	private T[] _array; // 0x0
	private int _size; // 0x0
	private int _version; // 0x0
	private object _syncRoot; // 0x0
	private const int DefaultCapacity = 4;

	// Properties
	public int Count { get; }
	private bool System.Collections.ICollection.IsSynchronized { get; }
	private object System.Collections.ICollection.SyncRoot { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8607030 Offset: 0x8607030 VA: 0x8607030
	|-Stack<char>..ctor
	|
	|-RVA: 0x86078F4 Offset: 0x86078F4 VA: 0x86078F4
	|-Stack<int>..ctor
	|
	|-RVA: 0x86081B8 Offset: 0x86081B8 VA: 0x86081B8
	|-Stack<long>..ctor
	|
	|-RVA: 0x8608A7C Offset: 0x8608A7C VA: 0x8608A7C
	|-Stack<object>..ctor
	|
	|-RVA: 0x8609384 Offset: 0x8609384 VA: 0x8609384
	|-Stack<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(int capacity) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8607084 Offset: 0x8607084 VA: 0x8607084
	|-Stack<char>..ctor
	|
	|-RVA: 0x8607948 Offset: 0x8607948 VA: 0x8607948
	|-Stack<int>..ctor
	|
	|-RVA: 0x860820C Offset: 0x860820C VA: 0x860820C
	|-Stack<long>..ctor
	|
	|-RVA: 0x8608AD0 Offset: 0x8608AD0 VA: 0x8608AD0
	|-Stack<object>..ctor
	|
	|-RVA: 0x8609408 Offset: 0x8609408 VA: 0x8609408
	|-Stack<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 10
	public int get_Count() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8607178 Offset: 0x8607178 VA: 0x8607178
	|-Stack<char>.get_Count
	|
	|-RVA: 0x8607A3C Offset: 0x8607A3C VA: 0x8607A3C
	|-Stack<int>.get_Count
	|
	|-RVA: 0x8608300 Offset: 0x8608300 VA: 0x8608300
	|-Stack<long>.get_Count
	|
	|-RVA: 0x8608BC4 Offset: 0x8608BC4 VA: 0x8608BC4
	|-Stack<object>.get_Count
	|
	|-RVA: 0x86094FC Offset: 0x86094FC VA: 0x86094FC
	|-Stack<__Il2CppFullySharedGenericType>.get_Count
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private bool System.Collections.ICollection.get_IsSynchronized() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8607180 Offset: 0x8607180 VA: 0x8607180
	|-Stack<char>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8607A44 Offset: 0x8607A44 VA: 0x8607A44
	|-Stack<int>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8608308 Offset: 0x8608308 VA: 0x8608308
	|-Stack<long>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8608BCC Offset: 0x8608BCC VA: 0x8608BCC
	|-Stack<object>.System.Collections.ICollection.get_IsSynchronized
	|
	|-RVA: 0x8609504 Offset: 0x8609504 VA: 0x8609504
	|-Stack<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_IsSynchronized
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private object System.Collections.ICollection.get_SyncRoot() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8607188 Offset: 0x8607188 VA: 0x8607188
	|-Stack<char>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8607A4C Offset: 0x8607A4C VA: 0x8607A4C
	|-Stack<int>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8608310 Offset: 0x8608310 VA: 0x8608310
	|-Stack<long>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x8608BD4 Offset: 0x8608BD4 VA: 0x8608BD4
	|-Stack<object>.System.Collections.ICollection.get_SyncRoot
	|
	|-RVA: 0x860950C Offset: 0x860950C VA: 0x860950C
	|-Stack<__Il2CppFullySharedGenericType>.System.Collections.ICollection.get_SyncRoot
	*/

	// RVA: -1 Offset: -1
	public void Clear() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8607210 Offset: 0x8607210 VA: 0x8607210
	|-Stack<char>.Clear
	|
	|-RVA: 0x8607AD4 Offset: 0x8607AD4 VA: 0x8607AD4
	|-Stack<int>.Clear
	|
	|-RVA: 0x8608398 Offset: 0x8608398 VA: 0x8608398
	|-Stack<long>.Clear
	|
	|-RVA: 0x8608C5C Offset: 0x8608C5C VA: 0x8608C5C
	|-Stack<object>.Clear
	|
	|-RVA: 0x8609594 Offset: 0x8609594 VA: 0x8609594
	|-Stack<__Il2CppFullySharedGenericType>.Clear
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private void System.Collections.ICollection.CopyTo(Array array, int arrayIndex) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8607220 Offset: 0x8607220 VA: 0x8607220
	|-Stack<char>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8607AE4 Offset: 0x8607AE4 VA: 0x8607AE4
	|-Stack<int>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x86083A8 Offset: 0x86083A8 VA: 0x86083A8
	|-Stack<long>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8608C98 Offset: 0x8608C98 VA: 0x8608C98
	|-Stack<object>.System.Collections.ICollection.CopyTo
	|
	|-RVA: 0x8609614 Offset: 0x8609614 VA: 0x8609614
	|-Stack<__Il2CppFullySharedGenericType>.System.Collections.ICollection.CopyTo
	*/

	// RVA: -1 Offset: -1
	public Stack.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86074D0 Offset: 0x86074D0 VA: 0x86074D0
	|-Stack<char>.GetEnumerator
	|
	|-RVA: 0x8607D94 Offset: 0x8607D94 VA: 0x8607D94
	|-Stack<int>.GetEnumerator
	|
	|-RVA: 0x8608658 Offset: 0x8608658 VA: 0x8608658
	|-Stack<long>.GetEnumerator
	|
	|-RVA: 0x8608F48 Offset: 0x8608F48 VA: 0x8608F48
	|-Stack<object>.GetEnumerator
	|
	|-RVA: 0x86098C4 Offset: 0x86098C4 VA: 0x86098C4
	|-Stack<__Il2CppFullySharedGenericType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860751C Offset: 0x860751C VA: 0x860751C
	|-Stack<char>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8607DE0 Offset: 0x8607DE0 VA: 0x8607DE0
	|-Stack<int>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x86086A4 Offset: 0x86086A4 VA: 0x86086A4
	|-Stack<long>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x8608F94 Offset: 0x8608F94 VA: 0x8608F94
	|-Stack<object>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x86099AC Offset: 0x86099AC VA: 0x86099AC
	|-Stack<__Il2CppFullySharedGenericType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86075AC Offset: 0x86075AC VA: 0x86075AC
	|-Stack<char>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8607E70 Offset: 0x8607E70 VA: 0x8607E70
	|-Stack<int>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8608734 Offset: 0x8608734 VA: 0x8608734
	|-Stack<long>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8609024 Offset: 0x8609024 VA: 0x8609024
	|-Stack<object>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x8609A9C Offset: 0x8609A9C VA: 0x8609A9C
	|-Stack<__Il2CppFullySharedGenericType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1
	public T Peek() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x860763C Offset: 0x860763C VA: 0x860763C
	|-Stack<char>.Peek
	|
	|-RVA: 0x8607F00 Offset: 0x8607F00 VA: 0x8607F00
	|-Stack<int>.Peek
	|
	|-RVA: 0x86087C4 Offset: 0x86087C4 VA: 0x86087C4
	|-Stack<long>.Peek
	|
	|-RVA: 0x86090B4 Offset: 0x86090B4 VA: 0x86090B4
	|-Stack<object>.Peek
	|
	|-RVA: 0x8609B8C Offset: 0x8609B8C VA: 0x8609B8C
	|-Stack<__Il2CppFullySharedGenericType>.Peek
	*/

	// RVA: -1 Offset: -1
	public T Pop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86076D4 Offset: 0x86076D4 VA: 0x86076D4
	|-Stack<char>.Pop
	|
	|-RVA: 0x8607F98 Offset: 0x8607F98 VA: 0x8607F98
	|-Stack<int>.Pop
	|
	|-RVA: 0x860885C Offset: 0x860885C VA: 0x860885C
	|-Stack<long>.Pop
	|
	|-RVA: 0x860914C Offset: 0x860914C VA: 0x860914C
	|-Stack<object>.Pop
	|
	|-RVA: 0x8609C80 Offset: 0x8609C80 VA: 0x8609C80
	|-Stack<__Il2CppFullySharedGenericType>.Pop
	*/

	// RVA: -1 Offset: -1
	public void Push(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8607778 Offset: 0x8607778 VA: 0x8607778
	|-Stack<char>.Push
	|
	|-RVA: 0x860803C Offset: 0x860803C VA: 0x860803C
	|-Stack<int>.Push
	|
	|-RVA: 0x8608900 Offset: 0x8608900 VA: 0x8608900
	|-Stack<long>.Push
	|
	|-RVA: 0x8609200 Offset: 0x8609200 VA: 0x8609200
	|-Stack<object>.Push
	|
	|-RVA: 0x8609EF0 Offset: 0x8609EF0 VA: 0x8609EF0
	|-Stack<__Il2CppFullySharedGenericType>.Push
	*/

	// RVA: -1 Offset: -1
	private void PushWithResize(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8607800 Offset: 0x8607800 VA: 0x8607800
	|-Stack<char>.PushWithResize
	|
	|-RVA: 0x86080C4 Offset: 0x86080C4 VA: 0x86080C4
	|-Stack<int>.PushWithResize
	|
	|-RVA: 0x8608988 Offset: 0x8608988 VA: 0x8608988
	|-Stack<long>.PushWithResize
	|
	|-RVA: 0x8609288 Offset: 0x8609288 VA: 0x8609288
	|-Stack<object>.PushWithResize
	|
	|-RVA: 0x860A178 Offset: 0x860A178 VA: 0x860A178
	|-Stack<__Il2CppFullySharedGenericType>.PushWithResize
	*/

	// RVA: -1 Offset: -1
	private void ThrowForEmptyStack() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86078A8 Offset: 0x86078A8 VA: 0x86078A8
	|-Stack<char>.ThrowForEmptyStack
	|
	|-RVA: 0x860816C Offset: 0x860816C VA: 0x860816C
	|-Stack<int>.ThrowForEmptyStack
	|
	|-RVA: 0x8608A30 Offset: 0x8608A30 VA: 0x8608A30
	|-Stack<long>.ThrowForEmptyStack
	|
	|-RVA: 0x8609338 Offset: 0x8609338 VA: 0x8609338
	|-Stack<object>.ThrowForEmptyStack
	|
	|-RVA: 0x860A38C Offset: 0x860A38C VA: 0x860A38C
	|-Stack<__Il2CppFullySharedGenericType>.ThrowForEmptyStack
	*/
}

// Dll : mscorlib.dll
// Namespace: 
[Serializable]
public struct Enumerator<T> : IEnumerator<T>, IDisposable, IEnumerator // TypeDefIndex: 41387
{

	// Fields
	private readonly Stack<T> _stack; // 0x0
	private readonly int _version; // 0x0
	private int _index; // 0x0
	private T _currentElement; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal void .ctor(Stack<T> stack) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE1624 Offset: 0x7EE1624 VA: 0x7EE1624
	|-Stack.Enumerator<char>..ctor
	|
	|-RVA: 0x7EE7F08 Offset: 0x7EE7F08 VA: 0x7EE7F08
	|-Stack.Enumerator<int>..ctor
	|
	|-RVA: 0x7EE9B14 Offset: 0x7EE9B14 VA: 0x7EE9B14
	|-Stack.Enumerator<long>..ctor
	|
	|-RVA: 0x7EEE760 Offset: 0x7EEE760 VA: 0x7EEE760
	|-Stack.Enumerator<object>..ctor
	|
	|-RVA: 0x7F071E0 Offset: 0x7F071E0 VA: 0x7F071E0
	|-Stack.Enumerator<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE16A4 Offset: 0x7EE16A4 VA: 0x7EE16A4
	|-Stack.Enumerator<char>.Dispose
	|
	|-RVA: 0x7EE7F90 Offset: 0x7EE7F90 VA: 0x7EE7F90
	|-Stack.Enumerator<int>.Dispose
	|
	|-RVA: 0x7EE9B94 Offset: 0x7EE9B94 VA: 0x7EE9B94
	|-Stack.Enumerator<long>.Dispose
	|
	|-RVA: 0x7EEE7E0 Offset: 0x7EEE7E0 VA: 0x7EEE7E0
	|-Stack.Enumerator<object>.Dispose
	|
	|-RVA: 0x7F073F4 Offset: 0x7F073F4 VA: 0x7F073F4
	|-Stack.Enumerator<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE16BC Offset: 0x7EE16BC VA: 0x7EE16BC
	|-Stack.Enumerator<char>.MoveNext
	|
	|-RVA: 0x7EE7FA8 Offset: 0x7EE7FA8 VA: 0x7EE7FA8
	|-Stack.Enumerator<int>.MoveNext
	|
	|-RVA: 0x7EE9BAC Offset: 0x7EE9BAC VA: 0x7EE9BAC
	|-Stack.Enumerator<long>.MoveNext
	|
	|-RVA: 0x7EEE7F8 Offset: 0x7EEE7F8 VA: 0x7EEE7F8
	|-Stack.Enumerator<object>.MoveNext
	|
	|-RVA: 0x7F074EC Offset: 0x7F074EC VA: 0x7F074EC
	|-Stack.Enumerator<__Il2CppFullySharedGenericType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE17A8 Offset: 0x7EE17A8 VA: 0x7EE17A8
	|-Stack.Enumerator<char>.get_Current
	|
	|-RVA: 0x7EE8094 Offset: 0x7EE8094 VA: 0x7EE8094
	|-Stack.Enumerator<int>.get_Current
	|
	|-RVA: 0x7EE9C98 Offset: 0x7EE9C98 VA: 0x7EE9C98
	|-Stack.Enumerator<long>.get_Current
	|
	|-RVA: 0x7EEE8E8 Offset: 0x7EEE8E8 VA: 0x7EEE8E8
	|-Stack.Enumerator<object>.get_Current
	|
	|-RVA: 0x7F07A90 Offset: 0x7F07A90 VA: 0x7F07A90
	|-Stack.Enumerator<__Il2CppFullySharedGenericType>.get_Current
	*/

	// RVA: -1 Offset: -1
	private void ThrowEnumerationNotStartedOrEnded() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE1850 Offset: 0x7EE1850 VA: 0x7EE1850
	|-Stack.Enumerator<char>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EE813C Offset: 0x7EE813C VA: 0x7EE813C
	|-Stack.Enumerator<int>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EE9D40 Offset: 0x7EE9D40 VA: 0x7EE9D40
	|-Stack.Enumerator<long>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7EEE990 Offset: 0x7EEE990 VA: 0x7EEE990
	|-Stack.Enumerator<object>.ThrowEnumerationNotStartedOrEnded
	|
	|-RVA: 0x7F07C8C Offset: 0x7F07C8C VA: 0x7F07C8C
	|-Stack.Enumerator<__Il2CppFullySharedGenericType>.ThrowEnumerationNotStartedOrEnded
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE1918 Offset: 0x7EE1918 VA: 0x7EE1918
	|-Stack.Enumerator<char>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE8204 Offset: 0x7EE8204 VA: 0x7EE8204
	|-Stack.Enumerator<int>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EE9E08 Offset: 0x7EE9E08 VA: 0x7EE9E08
	|-Stack.Enumerator<long>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EEEA58 Offset: 0x7EEEA58 VA: 0x7EEEA58
	|-Stack.Enumerator<object>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7F07D44 Offset: 0x7F07D44 VA: 0x7F07D44
	|-Stack.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EE19DC Offset: 0x7EE19DC VA: 0x7EE19DC
	|-Stack.Enumerator<char>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE82C8 Offset: 0x7EE82C8 VA: 0x7EE82C8
	|-Stack.Enumerator<int>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EE9ECC Offset: 0x7EE9ECC VA: 0x7EE9ECC
	|-Stack.Enumerator<long>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7EEEB28 Offset: 0x7EEEB28 VA: 0x7EEEB28
	|-Stack.Enumerator<object>.System.Collections.IEnumerator.Reset
	|
	|-RVA: 0x7F07ED0 Offset: 0x7F07ED0 VA: 0x7F07ED0
	|-Stack.Enumerator<__Il2CppFullySharedGenericType>.System.Collections.IEnumerator.Reset
	*/
}
