// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public struct ValueTuple<T1, T2, T3> : IEquatable<ValueTuple<T1, T2, T3>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2, T3>>, IValueTupleInternal, ITuple // TypeDefIndex: 40098
{

	// Fields
	public T1 Item1; // 0x0
	public T2 Item2; // 0x0
	public T3 Item3; // 0x0

	// Properties
	private int System.Runtime.CompilerServices.ITuple.Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1, T2 item2, T3 item3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D4824 Offset: 0x86D4824 VA: 0x86D4824
	|-ValueTuple<object, int, int>..ctor
	|
	|-RVA: 0x86D62A0 Offset: 0x86D62A0 VA: 0x86D62A0
	|-ValueTuple<object, object, float>..ctor
	|
	|-RVA: 0x86D7C64 Offset: 0x86D7C64 VA: 0x86D7C64
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D4898 Offset: 0x86D4898 VA: 0x86D4898
	|-ValueTuple<object, int, int>.Equals
	|
	|-RVA: 0x86D6330 Offset: 0x86D6330 VA: 0x86D6330
	|-ValueTuple<object, object, float>.Equals
	|
	|-RVA: 0x86D7FD8 Offset: 0x86D7FD8 VA: 0x86D7FD8
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(ValueTuple<T1, T2, T3> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D4A24 Offset: 0x86D4A24 VA: 0x86D4A24
	|-ValueTuple<object, int, int>.Equals
	|
	|-RVA: 0x86D64E4 Offset: 0x86D64E4 VA: 0x86D64E4
	|-ValueTuple<object, object, float>.Equals
	|
	|-RVA: 0x86D822C Offset: 0x86D822C VA: 0x86D822C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D4BEC Offset: 0x86D4BEC VA: 0x86D4BEC
	|-ValueTuple<object, int, int>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x86D66E8 Offset: 0x86D66E8 VA: 0x86D66E8
	|-ValueTuple<object, object, float>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x86D8B6C Offset: 0x86D8B6C VA: 0x86D8B6C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private int System.IComparable.CompareTo(object other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D5018 Offset: 0x86D5018 VA: 0x86D5018
	|-ValueTuple<object, int, int>.System.IComparable.CompareTo
	|
	|-RVA: 0x86D6A9C Offset: 0x86D6A9C VA: 0x86D6A9C
	|-ValueTuple<object, object, float>.System.IComparable.CompareTo
	|
	|-RVA: 0x86D944C Offset: 0x86D944C VA: 0x86D944C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int CompareTo(ValueTuple<T1, T2, T3> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D5254 Offset: 0x86D5254 VA: 0x86D5254
	|-ValueTuple<object, int, int>.CompareTo
	|
	|-RVA: 0x86D6CE8 Offset: 0x86D6CE8 VA: 0x86D6CE8
	|-ValueTuple<object, object, float>.CompareTo
	|
	|-RVA: 0x86D9790 Offset: 0x86D9790 VA: 0x86D9790
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D5418 Offset: 0x86D5418 VA: 0x86D5418
	|-ValueTuple<object, int, int>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x86D6EE8 Offset: 0x86D6EE8 VA: 0x86D6EE8
	|-ValueTuple<object, object, float>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x86DA09C Offset: 0x86DA09C VA: 0x86DA09C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D58E4 Offset: 0x86D58E4 VA: 0x86D58E4
	|-ValueTuple<object, int, int>.GetHashCode
	|
	|-RVA: 0x86D7344 Offset: 0x86D7344 VA: 0x86D7344
	|-ValueTuple<object, object, float>.GetHashCode
	|
	|-RVA: 0x86DAA34 Offset: 0x86DAA34 VA: 0x86DAA34
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D59B4 Offset: 0x86D59B4 VA: 0x86D59B4
	|-ValueTuple<object, int, int>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x86D7400 Offset: 0x86D7400 VA: 0x86D7400
	|-ValueTuple<object, object, float>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x86DB494 Offset: 0x86DB494 VA: 0x86DB494
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1
	private int GetHashCodeCore(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D5A9C Offset: 0x86D5A9C VA: 0x86D5A9C
	|-ValueTuple<object, int, int>.GetHashCodeCore
	|
	|-RVA: 0x86D74E8 Offset: 0x86D74E8 VA: 0x86D74E8
	|-ValueTuple<object, object, float>.GetHashCodeCore
	|
	|-RVA: 0x86DB63C Offset: 0x86DB63C VA: 0x86DB63C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCodeCore
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D5D04 Offset: 0x86D5D04 VA: 0x86D5D04
	|-ValueTuple<object, int, int>.System.IValueTupleInternal.GetHashCode
	|
	|-RVA: 0x86D7710 Offset: 0x86D7710 VA: 0x86D7710
	|-ValueTuple<object, object, float>.System.IValueTupleInternal.GetHashCode
	|
	|-RVA: 0x86DBB44 Offset: 0x86DBB44 VA: 0x86DBB44
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IValueTupleInternal.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D5DEC Offset: 0x86D5DEC VA: 0x86D5DEC
	|-ValueTuple<object, int, int>.ToString
	|
	|-RVA: 0x86D77F8 Offset: 0x86D77F8 VA: 0x86D77F8
	|-ValueTuple<object, object, float>.ToString
	|
	|-RVA: 0x86DBCEC Offset: 0x86DBCEC VA: 0x86DBCEC
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private string System.IValueTupleInternal.ToStringEnd() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D605C Offset: 0x86D605C VA: 0x86D605C
	|-ValueTuple<object, int, int>.System.IValueTupleInternal.ToStringEnd
	|
	|-RVA: 0x86D7A44 Offset: 0x86D7A44 VA: 0x86D7A44
	|-ValueTuple<object, object, float>.System.IValueTupleInternal.ToStringEnd
	|
	|-RVA: 0x86DC8F8 Offset: 0x86DC8F8 VA: 0x86DC8F8
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IValueTupleInternal.ToStringEnd
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private int System.Runtime.CompilerServices.ITuple.get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86D6290 Offset: 0x86D6290 VA: 0x86D6290
	|-ValueTuple<object, int, int>.System.Runtime.CompilerServices.ITuple.get_Length
	|
	|-RVA: 0x86D7C54 Offset: 0x86D7C54 VA: 0x86D7C54
	|-ValueTuple<object, object, float>.System.Runtime.CompilerServices.ITuple.get_Length
	|
	|-RVA: 0x86DD4AC Offset: 0x86DD4AC VA: 0x86DD4AC
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Runtime.CompilerServices.ITuple.get_Length
	*/
}
