// Dll : mscorlib.dll
// Namespace: System
[Serializable]
public class Tuple<T1, T2, T3> : IStructuralEquatable, IStructuralComparable, IComparable, ITupleInternal, ITuple // TypeDefIndex: 40083
{

	// Fields
	private readonly T1 m_Item1; // 0x0
	private readonly T2 m_Item2; // 0x0
	private readonly T3 m_Item3; // 0x0

	// Properties
	public T1 Item1 { get; }
	public T2 Item2 { get; }
	public T3 Item3 { get; }
	private int System.Runtime.CompilerServices.ITuple.Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public T1 get_Item1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623020 Offset: 0x8623020 VA: 0x8623020
	|-Tuple<object, object, object>.get_Item1
	|
	|-RVA: 0x8623CB4 Offset: 0x8623CB4 VA: 0x8623CB4
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item1
	*/

	// RVA: -1 Offset: -1
	public T2 get_Item2() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623028 Offset: 0x8623028 VA: 0x8623028
	|-Tuple<object, object, object>.get_Item2
	|
	|-RVA: 0x8623D3C Offset: 0x8623D3C VA: 0x8623D3C
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item2
	*/

	// RVA: -1 Offset: -1
	public T3 get_Item3() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623030 Offset: 0x8623030 VA: 0x8623030
	|-Tuple<object, object, object>.get_Item3
	|
	|-RVA: 0x8623DC8 Offset: 0x8623DC8 VA: 0x8623DC8
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item3
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T1 item1, T2 item2, T3 item3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623038 Offset: 0x8623038 VA: 0x8623038
	|-Tuple<object, object, object>..ctor
	|
	|-RVA: 0x8623E54 Offset: 0x8623E54 VA: 0x8623E54
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x862309C Offset: 0x862309C VA: 0x862309C
	|-Tuple<object, object, object>.Equals
	|
	|-RVA: 0x8624108 Offset: 0x8624108 VA: 0x8624108
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	private bool System.Collections.IStructuralEquatable.Equals(object other, IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623184 Offset: 0x8623184 VA: 0x8623184
	|-Tuple<object, object, object>.System.Collections.IStructuralEquatable.Equals
	|
	|-RVA: 0x86241F0 Offset: 0x86241F0 VA: 0x86241F0
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 7
	private int System.IComparable.CompareTo(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623420 Offset: 0x8623420 VA: 0x8623420
	|-Tuple<object, object, object>.System.IComparable.CompareTo
	|
	|-RVA: 0x8624838 Offset: 0x8624838 VA: 0x8624838
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.IComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 6
	private int System.Collections.IStructuralComparable.CompareTo(object other, IComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623508 Offset: 0x8623508 VA: 0x8623508
	|-Tuple<object, object, object>.System.Collections.IStructuralComparable.CompareTo
	|
	|-RVA: 0x8624920 Offset: 0x8624920 VA: 0x8624920
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralComparable.CompareTo
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623840 Offset: 0x8623840 VA: 0x8623840
	|-Tuple<object, object, object>.GetHashCode
	|
	|-RVA: 0x8624FD0 Offset: 0x8624FD0 VA: 0x8624FD0
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 5
	private int System.Collections.IStructuralEquatable.GetHashCode(IEqualityComparer comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x862391C Offset: 0x862391C VA: 0x862391C
	|-Tuple<object, object, object>.System.Collections.IStructuralEquatable.GetHashCode
	|
	|-RVA: 0x86250AC Offset: 0x86250AC VA: 0x86250AC
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Collections.IStructuralEquatable.GetHashCode
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623AEC Offset: 0x8623AEC VA: 0x8623AEC
	|-Tuple<object, object, object>.ToString
	|
	|-RVA: 0x86254D0 Offset: 0x86254D0 VA: 0x86254D0
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 8
	private string System.ITupleInternal.ToString(StringBuilder sb) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623BE0 Offset: 0x8623BE0 VA: 0x8623BE0
	|-Tuple<object, object, object>.System.ITupleInternal.ToString
	|
	|-RVA: 0x86255C4 Offset: 0x86255C4 VA: 0x86255C4
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.ITupleInternal.ToString
	*/

	// RVA: -1 Offset: -1 Slot: 9
	private int System.Runtime.CompilerServices.ITuple.get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8623CAC Offset: 0x8623CAC VA: 0x8623CAC
	|-Tuple<object, object, object>.System.Runtime.CompilerServices.ITuple.get_Length
	|
	|-RVA: 0x86258EC Offset: 0x86258EC VA: 0x86258EC
	|-Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.System.Runtime.CompilerServices.ITuple.get_Length
	*/
}
