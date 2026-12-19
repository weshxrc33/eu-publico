// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public struct ValueTuple<T1, T2, T3, T4, T5> : IEquatable<ValueTuple<T1, T2, T3, T4, T5>>, IStructuralEquatable, IStructuralComparable, IComparable, IComparable<ValueTuple<T1, T2, T3, T4, T5>>, IValueTupleInternal, ITuple // TypeDefIndex: 40099
{

	// Fields
	public T1 Item1; // 0x0
	public T2 Item2; // 0x0
	public T3 Item3; // 0x0
	public T4 Item4; // 0x0
	public T5 Item5; // 0x0

	// Properties
	private int System.Runtime.CompilerServices.ITuple.Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1, T2 item2, T3 item3, T4 item4, T5 item5) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DD4BC Offset: 0x86DD4BC VA: 0x86DD4BC
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>..ctor
	|
	|-RVA: 0x86DFC3C Offset: 0x86DFC3C VA: 0x86DFC3C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DD4EC Offset: 0x86DD4EC VA: 0x86DD4EC
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.Equals
	|
	|-RVA: 0x86E01D8 Offset: 0x86E01D8 VA: 0x86E01D8
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(ValueTuple<T1, T2, T3, T4, T5> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DD698 Offset: 0x86DD698 VA: 0x86DD698
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.Equals
	|
	|-RVA: 0x86E042C Offset: 0x86E042C VA: 0x86E042C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DD988 Offset: 0x86DD988 VA: 0x86DD988
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x86E12E4 Offset: 0x86E12E4 VA: 0x86E12E4
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private int System.IComparable.CompareTo(object other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DDFB4 Offset: 0x86DDFB4 VA: 0x86DDFB4
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.System.IComparable.CompareTo
	|
	|-RVA: 0x86E1F88 Offset: 0x86E1F88 VA: 0x86E1F88
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 9
	public int CompareTo(ValueTuple<T1, T2, T3, T4, T5> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DE1F0 Offset: 0x86DE1F0 VA: 0x86DE1F0
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.CompareTo
	|
	|-RVA: 0x86E22CC Offset: 0x86E22CC VA: 0x86E22CC
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DE4DC Offset: 0x86DE4DC VA: 0x86DE4DC
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x86E315C Offset: 0x86E315C VA: 0x86E315C
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DEC58 Offset: 0x86DEC58 VA: 0x86DEC58
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.GetHashCode
	|
	|-RVA: 0x86E3F60 Offset: 0x86E3F60 VA: 0x86E3F60
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DEE68 Offset: 0x86DEE68 VA: 0x86DEE68
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x86E50B0 Offset: 0x86E50B0 VA: 0x86E50B0
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1
	private int GetHashCodeCore(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DEF50 Offset: 0x86DEF50 VA: 0x86DEF50
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.GetHashCodeCore
	|
	|-RVA: 0x86E5258 Offset: 0x86E5258 VA: 0x86E5258
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCodeCore
	*/

	// RVA: -1 Offset: -1 Slot: 10
	private int System.IValueTupleInternal.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DF3A0 Offset: 0x86DF3A0 VA: 0x86DF3A0
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.System.IValueTupleInternal.GetHashCode
	|
	|-RVA: 0x86E5A50 Offset: 0x86E5A50 VA: 0x86E5A50
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IValueTupleInternal.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DF488 Offset: 0x86DF488 VA: 0x86DF488
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.ToString
	|
	|-RVA: 0x86E5BF8 Offset: 0x86E5BF8 VA: 0x86E5BF8
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 11
	private string System.IValueTupleInternal.ToStringEnd() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DF878 Offset: 0x86DF878 VA: 0x86DF878
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.System.IValueTupleInternal.ToStringEnd
	|
	|-RVA: 0x86E6F44 Offset: 0x86E6F44 VA: 0x86E6F44
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IValueTupleInternal.ToStringEnd
	*/

	// RVA: -1 Offset: -1 Slot: 12
	private int System.Runtime.CompilerServices.ITuple.get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86DFC2C Offset: 0x86DFC2C VA: 0x86DFC2C
	|-ValueTuple<IntPtr, int, IntPtr, int, bool>.System.Runtime.CompilerServices.ITuple.get_Length
	|
	|-RVA: 0x86E8228 Offset: 0x86E8228 VA: 0x86E8228
	|-ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Runtime.CompilerServices.ITuple.get_Length
	*/
}
