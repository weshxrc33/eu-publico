// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public struct ValueTuple<T1, T2> : IEquatable<ValueTuple<T1, T2>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2>>, IValueTupleInternal, ITuple // TypeDefIndex: 40097
{

	// Fields
	public T1 Item1; // 0x0
	public T2 Item2; // 0x0

	// Properties
	private int System.Runtime.CompilerServices.ITuple.Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1, T2 item2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CDE88 Offset: 0x86CDE88 VA: 0x86CDE88
	|-ValueTuple<int, int>..ctor
	|
	|-RVA: 0x86CF4C4 Offset: 0x86CF4C4 VA: 0x86CF4C4
	|-ValueTuple<object, object>..ctor
	|
	|-RVA: 0x86D080C Offset: 0x86D080C VA: 0x86D080C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CDE98 Offset: 0x86CDE98 VA: 0x86CDE98
	|-ValueTuple<int, int>.Equals
	|
	|-RVA: 0x86CF52C Offset: 0x86CF52C VA: 0x86CF52C
	|-ValueTuple<object, object>.Equals
	|
	|-RVA: 0x86D0A74 Offset: 0x86D0A74 VA: 0x86D0A74
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(ValueTuple<T1, T2> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CE044 Offset: 0x86CE044 VA: 0x86CE044
	|-ValueTuple<int, int>.Equals
	|
	|-RVA: 0x86CF6B8 Offset: 0x86CF6B8 VA: 0x86CF6B8
	|-ValueTuple<object, object>.Equals
	|
	|-RVA: 0x86D0CC8 Offset: 0x86D0CC8 VA: 0x86D0CC8
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CE188 Offset: 0x86CE188 VA: 0x86CE188
	|-ValueTuple<int, int>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x86CF7FC Offset: 0x86CF7FC VA: 0x86CF7FC
	|-ValueTuple<object, object>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x86D1320 Offset: 0x86D1320 VA: 0x86D1320
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private int System.IComparable.CompareTo(object other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CE53C Offset: 0x86CE53C VA: 0x86CE53C
	|-ValueTuple<int, int>.System.IComparable.CompareTo
	|
	|-RVA: 0x86CFA98 Offset: 0x86CFA98 VA: 0x86CFA98
	|-ValueTuple<object, object>.System.IComparable.CompareTo
	|
	|-RVA: 0x86D19CC Offset: 0x86D19CC VA: 0x86D19CC
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int CompareTo(ValueTuple<T1, T2> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CE774 Offset: 0x86CE774 VA: 0x86CE774
	|-ValueTuple<int, int>.CompareTo
	|
	|-RVA: 0x86CFCD4 Offset: 0x86CFCD4 VA: 0x86CFCD4
	|-ValueTuple<object, object>.CompareTo
	|
	|-RVA: 0x86D1D10 Offset: 0x86D1D10 VA: 0x86D1D10
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CE8B8 Offset: 0x86CE8B8 VA: 0x86CE8B8
	|-ValueTuple<int, int>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x86CFE18 Offset: 0x86CFE18 VA: 0x86CFE18
	|-ValueTuple<object, object>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x86D2358 Offset: 0x86D2358 VA: 0x86D2358
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CED0C Offset: 0x86CED0C VA: 0x86CED0C
	|-ValueTuple<int, int>.GetHashCode
	|
	|-RVA: 0x86D0164 Offset: 0x86D0164 VA: 0x86D0164
	|-ValueTuple<object, object>.GetHashCode
	|
	|-RVA: 0x86D2AA4 Offset: 0x86D2AA4 VA: 0x86D2AA4
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CEDB4 Offset: 0x86CEDB4 VA: 0x86CEDB4
	|-ValueTuple<int, int>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x86D026C Offset: 0x86D026C VA: 0x86D026C
	|-ValueTuple<object, object>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x86D3184 Offset: 0x86D3184 VA: 0x86D3184
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1
	private int GetHashCodeCore(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CEE9C Offset: 0x86CEE9C VA: 0x86CEE9C
	|-ValueTuple<int, int>.GetHashCodeCore
	|
	|-RVA: 0x86D034C Offset: 0x86D034C VA: 0x86D034C
	|-ValueTuple<object, object>.GetHashCodeCore
	|
	|-RVA: 0x86D332C Offset: 0x86D332C VA: 0x86D332C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCodeCore
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CF0BC Offset: 0x86CF0BC VA: 0x86CF0BC
	|-ValueTuple<int, int>.System.IValueTupleInternal.GetHashCode
	|
	|-RVA: 0x86D04A4 Offset: 0x86D04A4 VA: 0x86D04A4
	|-ValueTuple<object, object>.System.IValueTupleInternal.GetHashCode
	|
	|-RVA: 0x86D36C4 Offset: 0x86D36C4 VA: 0x86D36C4
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IValueTupleInternal.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CF1A4 Offset: 0x86CF1A4 VA: 0x86CF1A4
	|-ValueTuple<int, int>.ToString
	|
	|-RVA: 0x86D0584 Offset: 0x86D0584 VA: 0x86D0584
	|-ValueTuple<object, object>.ToString
	|
	|-RVA: 0x86D386C Offset: 0x86D386C VA: 0x86D386C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private string System.IValueTupleInternal.ToStringEnd() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CF39C Offset: 0x86CF39C VA: 0x86CF39C
	|-ValueTuple<int, int>.System.IValueTupleInternal.ToStringEnd
	|
	|-RVA: 0x86D0730 Offset: 0x86D0730 VA: 0x86D0730
	|-ValueTuple<object, object>.System.IValueTupleInternal.ToStringEnd
	|
	|-RVA: 0x86D40D8 Offset: 0x86D40D8 VA: 0x86D40D8
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IValueTupleInternal.ToStringEnd
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private int System.Runtime.CompilerServices.ITuple.get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CF4B4 Offset: 0x86CF4B4 VA: 0x86CF4B4
	|-ValueTuple<int, int>.System.Runtime.CompilerServices.ITuple.get_Length
	|
	|-RVA: 0x86D07FC Offset: 0x86D07FC VA: 0x86D07FC
	|-ValueTuple<object, object>.System.Runtime.CompilerServices.ITuple.get_Length
	|
	|-RVA: 0x86D4814 Offset: 0x86D4814 VA: 0x86D4814
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Runtime.CompilerServices.ITuple.get_Length
	*/
}
