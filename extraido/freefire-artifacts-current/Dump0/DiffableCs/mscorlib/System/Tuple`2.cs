// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class Tuple<T1, T2> : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal, ITuple // TypeDefIndex: 40082
{

	// Fields
	private readonly T1 m_Item1; // 0x0
	private readonly T2 m_Item2; // 0x0

	// Properties
	public T1 Item1 { get; }
	public T2 Item2 { get; }
	private int System.Runtime.CompilerServices.ITuple.Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T1 get_Item1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x861FA1C Offset: 0x861FA1C VA: 0x861FA1C
	|-Tuple<object, object>.get_Item1
	|
	|-RVA: 0x86204D4 Offset: 0x86204D4 VA: 0x86204D4
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item1
	*/

	// RVA: -1 Offset: -1
	public T2 get_Item2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x861FA24 Offset: 0x861FA24 VA: 0x861FA24
	|-Tuple<object, object>.get_Item2
	|
	|-RVA: 0x862055C Offset: 0x862055C VA: 0x862055C
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item2
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1, T2 item2) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x861FA2C Offset: 0x861FA2C VA: 0x861FA2C
	|-Tuple<object, object>..ctor
	|
	|-RVA: 0x86205E8 Offset: 0x86205E8 VA: 0x86205E8
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x861FA7C Offset: 0x861FA7C VA: 0x861FA7C
	|-Tuple<object, object>.Equals
	|
	|-RVA: 0x86207C8 Offset: 0x86207C8 VA: 0x86207C8
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x861FB64 Offset: 0x861FB64 VA: 0x861FB64
	|-Tuple<object, object>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x86208B0 Offset: 0x86208B0 VA: 0x86208B0
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.IComparable.CompareTo(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x861FD70 Offset: 0x861FD70 VA: 0x861FD70
	|-Tuple<object, object>.System.IComparable.CompareTo
	|
	|-RVA: 0x8620D40 Offset: 0x8620D40 VA: 0x8620D40
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x861FE58 Offset: 0x861FE58 VA: 0x861FE58
	|-Tuple<object, object>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x8620E28 Offset: 0x8620E28 VA: 0x8620E28
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8620100 Offset: 0x8620100 VA: 0x8620100
	|-Tuple<object, object>.GetHashCode
	|
	|-RVA: 0x8621360 Offset: 0x8621360 VA: 0x8621360
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86201DC Offset: 0x86201DC VA: 0x86201DC
	|-Tuple<object, object>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x862143C Offset: 0x862143C VA: 0x862143C
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x862032C Offset: 0x862032C VA: 0x862032C
	|-Tuple<object, object>.ToString
	|
	|-RVA: 0x8621734 Offset: 0x8621734 VA: 0x8621734
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private string System.ITupleInternal.ToString(StringBuilder sb) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8620420 Offset: 0x8620420 VA: 0x8620420
	|-Tuple<object, object>.System.ITupleInternal.ToString
	|
	|-RVA: 0x8621828 Offset: 0x8621828 VA: 0x8621828
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.ITupleInternal.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private int System.Runtime.CompilerServices.ITuple.get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86204CC Offset: 0x86204CC VA: 0x86204CC
	|-Tuple<object, object>.System.Runtime.CompilerServices.ITuple.get_Length
	|
	|-RVA: 0x8621A7C Offset: 0x8621A7C VA: 0x8621A7C
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Runtime.CompilerServices.ITuple.get_Length
	*/
}
