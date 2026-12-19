// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public struct ValueTuple<T1> : IEquatable<ValueTuple<T1>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1>>, IValueTupleInternal, ITuple // TypeDefIndex: 40096
{

	// Fields
	public T1 Item1; // 0x0

	// Properties
	private int System.Runtime.CompilerServices.ITuple.Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CA124 Offset: 0x86CA124 VA: 0x86CA124
	|-ValueTuple<bool>..ctor
	|
	|-RVA: 0x86CB470 Offset: 0x86CB470 VA: 0x86CB470
	|-ValueTuple<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CA134 Offset: 0x86CA134 VA: 0x86CA134
	|-ValueTuple<bool>.Equals
	|
	|-RVA: 0x86CB5B8 Offset: 0x86CB5B8 VA: 0x86CB5B8
	|-ValueTuple<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(ValueTuple<T1> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CA344 Offset: 0x86CA344 VA: 0x86CA344
	|-ValueTuple<bool>.Equals
	|
	|-RVA: 0x86CB80C Offset: 0x86CB80C VA: 0x86CB80C
	|-ValueTuple<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CA47C Offset: 0x86CA47C VA: 0x86CA47C
	|-ValueTuple<bool>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x86CBB94 Offset: 0x86CBB94 VA: 0x86CBB94
	|-ValueTuple<__Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private int System.IComparable.CompareTo(object other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CA72C Offset: 0x86CA72C VA: 0x86CA72C
	|-ValueTuple<bool>.System.IComparable.CompareTo
	|
	|-RVA: 0x86CC020 Offset: 0x86CC020 VA: 0x86CC020
	|-ValueTuple<__Il2CppFullySharedGenericType>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int CompareTo(ValueTuple<T1> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CA9A4 Offset: 0x86CA9A4 VA: 0x86CA9A4
	|-ValueTuple<bool>.CompareTo
	|
	|-RVA: 0x86CC634 Offset: 0x86CC634 VA: 0x86CC634
	|-ValueTuple<__Il2CppFullySharedGenericType>.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CAADC Offset: 0x86CAADC VA: 0x86CAADC
	|-ValueTuple<bool>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x86CC9BC Offset: 0x86CC9BC VA: 0x86CC9BC
	|-ValueTuple<__Il2CppFullySharedGenericType>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CAE2C Offset: 0x86CAE2C VA: 0x86CAE2C
	|-ValueTuple<bool>.GetHashCode
	|
	|-RVA: 0x86CCED8 Offset: 0x86CCED8 VA: 0x86CCED8
	|-ValueTuple<__Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CAFC4 Offset: 0x86CAFC4 VA: 0x86CAFC4
	|-ValueTuple<bool>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x86CD278 Offset: 0x86CD278 VA: 0x86CD278
	|-ValueTuple<__Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CB110 Offset: 0x86CB110 VA: 0x86CB110
	|-ValueTuple<bool>.System.IValueTupleInternal.GetHashCode
	|
	|-RVA: 0x86CD48C Offset: 0x86CD48C VA: 0x86CD48C
	|-ValueTuple<__Il2CppFullySharedGenericType>.System.IValueTupleInternal.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CB25C Offset: 0x86CB25C VA: 0x86CB25C
	|-ValueTuple<bool>.ToString
	|
	|-RVA: 0x86CD6A0 Offset: 0x86CD6A0 VA: 0x86CD6A0
	|-ValueTuple<__Il2CppFullySharedGenericType>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private string System.IValueTupleInternal.ToStringEnd() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CB374 Offset: 0x86CB374 VA: 0x86CB374
	|-ValueTuple<bool>.System.IValueTupleInternal.ToStringEnd
	|
	|-RVA: 0x86CDA9C Offset: 0x86CDA9C VA: 0x86CDA9C
	|-ValueTuple<__Il2CppFullySharedGenericType>.System.IValueTupleInternal.ToStringEnd
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private int System.Runtime.CompilerServices.ITuple.get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86CB460 Offset: 0x86CB460 VA: 0x86CB460
	|-ValueTuple<bool>.System.Runtime.CompilerServices.ITuple.get_Length
	|
	|-RVA: 0x86CDE78 Offset: 0x86CDE78 VA: 0x86CDE78
	|-ValueTuple<__Il2CppFullySharedGenericType>.System.Runtime.CompilerServices.ITuple.get_Length
	*/
}
