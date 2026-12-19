// Dll : UnityEngine.CoreModule.dll
// Namespace: Unity.Collections
[DebuggerTypeProxy]
[NativeContainerSupportsMinMaxWriteRestriction]
[DefaultMember(ContainsGenericParameters = -37, , MemberName = , MemberName = , IsMulticast = , MetadataToken = , IsConstructedGenericMethod = , ContainsGenericParameters = , IsSpecialName = , IsSpecialName = , MetadataToken = , IsConstructedGenericMethod = , ContainsGenericParameters = , )]
public struct NativeSlice<T> : IEnumerable<T>, IEnumerable, IEquatable<NativeSlice<T>> // TypeDefIndex: 42180
{

	// Fields
	[NativeDisableUnsafePtrRestriction]
	internal byte* m_Buffer; // 0x0
	internal int m_Stride; // 0x0
	internal int m_Length; // 0x0

	// Properties
	public T Item { get; }
	public int Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844B684 Offset: 0x844B684 VA: 0x844B684
	|-NativeSlice<Vector3>.get_Item
	|
	|-RVA: 0x844BCBC Offset: 0x844BCBC VA: 0x844BCBC
	|-NativeSlice<__Il2CppFullySharedGenericStructType>.get_Item
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844B744 Offset: 0x844B744 VA: 0x844B744
	|-NativeSlice<Vector3>.get_Length
	|
	|-RVA: 0x844BE50 Offset: 0x844BE50 VA: 0x844BE50
	|-NativeSlice<__Il2CppFullySharedGenericStructType>.get_Length
	*/

	// RVA: -1 Offset: -1
	public NativeSlice.Enumerator<T> GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844B754 Offset: 0x844B754 VA: 0x844B754
	|-NativeSlice<Vector3>.GetEnumerator
	|
	|-RVA: 0x844BE60 Offset: 0x844BE60 VA: 0x844BE60
	|-NativeSlice<__Il2CppFullySharedGenericStructType>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private IEnumerator<T> System.Collections.Generic.IEnumerable<T>.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844B844 Offset: 0x844B844 VA: 0x844B844
	|-NativeSlice<Vector3>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	|
	|-RVA: 0x844BF50 Offset: 0x844BF50 VA: 0x844BF50
	|-NativeSlice<__Il2CppFullySharedGenericStructType>.System.Collections.Generic.IEnumerable<T>.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844B918 Offset: 0x844B918 VA: 0x844B918
	|-NativeSlice<Vector3>.System.Collections.IEnumerable.GetEnumerator
	|
	|-RVA: 0x844C024 Offset: 0x844C024 VA: 0x844C024
	|-NativeSlice<__Il2CppFullySharedGenericStructType>.System.Collections.IEnumerable.GetEnumerator
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool Equals(NativeSlice<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844BA4C Offset: 0x844BA4C VA: 0x844BA4C
	|-NativeSlice<Vector3>.Equals
	|
	|-RVA: 0x844C138 Offset: 0x844C138 VA: 0x844C138
	|-NativeSlice<__Il2CppFullySharedGenericStructType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844BAB4 Offset: 0x844BAB4 VA: 0x844BAB4
	|-NativeSlice<Vector3>.Equals
	|
	|-RVA: 0x844C1A0 Offset: 0x844C1A0 VA: 0x844C1A0
	|-NativeSlice<__Il2CppFullySharedGenericStructType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x844BC7C Offset: 0x844BC7C VA: 0x844BC7C
	|-NativeSlice<Vector3>.GetHashCode
	|
	|-RVA: 0x844C398 Offset: 0x844C398 VA: 0x844C398
	|-NativeSlice<__Il2CppFullySharedGenericStructType>.GetHashCode
	*/
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[ExcludeFromDocs]
public struct Enumerator<T> : IEnumerator<T>, IEnumerator, IDisposable // TypeDefIndex: 42179
{

	// Fields
	private NativeSlice<T> m_Array; // 0x0
	private int m_Index; // 0x0

	// Properties
	public T Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(ref NativeSlice<T> array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EFB414 Offset: 0x7EFB414 VA: 0x7EFB414
	|-NativeSlice.Enumerator<Vector3>..ctor
	|
	|-RVA: 0x7EFDBF8 Offset: 0x7EFDBF8 VA: 0x7EFDBF8
	|-NativeSlice.Enumerator<__Il2CppFullySharedGenericStructType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EFB43C Offset: 0x7EFB43C VA: 0x7EFB43C
	|-NativeSlice.Enumerator<Vector3>.Dispose
	|
	|-RVA: 0x7EFDC20 Offset: 0x7EFDC20 VA: 0x7EFDC20
	|-NativeSlice.Enumerator<__Il2CppFullySharedGenericStructType>.Dispose
	*/

	// RVA: -1 Offset: -1 Slot: 6
	public bool MoveNext() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EFB444 Offset: 0x7EFB444 VA: 0x7EFB444
	|-NativeSlice.Enumerator<Vector3>.MoveNext
	|
	|-RVA: 0x7EFDC28 Offset: 0x7EFDC28 VA: 0x7EFDC28
	|-NativeSlice.Enumerator<__Il2CppFullySharedGenericStructType>.MoveNext
	*/

	// RVA: -1 Offset: -1 Slot: 8
	public void Reset() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EFB50C Offset: 0x7EFB50C VA: 0x7EFB50C
	|-NativeSlice.Enumerator<Vector3>.Reset
	|
	|-RVA: 0x7EFDD00 Offset: 0x7EFDD00 VA: 0x7EFDD00
	|-NativeSlice.Enumerator<__Il2CppFullySharedGenericStructType>.Reset
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public T get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EFB524 Offset: 0x7EFB524 VA: 0x7EFB524
	|-NativeSlice.Enumerator<Vector3>.get_Current
	|
	|-RVA: 0x7EFDD18 Offset: 0x7EFDD18 VA: 0x7EFDD18
	|-NativeSlice.Enumerator<__Il2CppFullySharedGenericStructType>.get_Current
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7EFB60C Offset: 0x7EFB60C VA: 0x7EFB60C
	|-NativeSlice.Enumerator<Vector3>.System.Collections.IEnumerator.get_Current
	|
	|-RVA: 0x7EFDE9C Offset: 0x7EFDE9C VA: 0x7EFDE9C
	|-NativeSlice.Enumerator<__Il2CppFullySharedGenericStructType>.System.Collections.IEnumerator.get_Current
	*/
}
