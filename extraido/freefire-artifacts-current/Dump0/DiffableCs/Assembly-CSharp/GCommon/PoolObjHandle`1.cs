// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public struct PoolObjHandle<T> : IEquatable<PoolObjHandle<T>> // TypeDefIndex: 39430
{

	// Fields
	public uint _handleSeq; // 0x0
	public T _handleObj; // 0x0

	// Properties
	public bool HasValue { get; }
	public T handle { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3274 Offset: 0x84B3274 VA: 0x84B3274
	|-PoolObjHandle<object>..ctor
	*/

	// RVA: -1 Offset: -1
	public void Validate() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B32BC Offset: 0x84B32BC VA: 0x84B32BC
	|-PoolObjHandle<object>.Validate
	*/

	// RVA: -1 Offset: -1
	public void Release() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B32E4 Offset: 0x84B32E4 VA: 0x84B32E4
	|-PoolObjHandle<object>.Release
	*/

	// RVA: -1 Offset: -1
	public static bool op_Implicit(PoolObjHandle<T> ptr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B32FC Offset: 0x84B32FC VA: 0x84B32FC
	|-PoolObjHandle<object>.op_Implicit
	*/

	// RVA: -1 Offset: -1
	public bool get_HasValue() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3318 Offset: 0x84B3318 VA: 0x84B3318
	|-PoolObjHandle<object>.get_HasValue
	*/

	// RVA: -1 Offset: -1
	public static bool op_Equality(PoolObjHandle<T> lhs, PoolObjHandle<T> rhs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3360 Offset: 0x84B3360 VA: 0x84B3360
	|-PoolObjHandle<object>.op_Equality
	*/

	// RVA: -1 Offset: -1
	public static bool op_Inequality(PoolObjHandle<T> lhs, PoolObjHandle<T> rhs) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3370 Offset: 0x84B3370 VA: 0x84B3370
	|-PoolObjHandle<object>.op_Inequality
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(PoolObjHandle<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3380 Offset: 0x84B3380 VA: 0x84B3380
	|-PoolObjHandle<object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3440 Offset: 0x84B3440 VA: 0x84B3440
	|-PoolObjHandle<object>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3648 Offset: 0x84B3648 VA: 0x84B3648
	|-PoolObjHandle<object>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	public static T op_Implicit(PoolObjHandle<T> ptr) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3710 Offset: 0x84B3710 VA: 0x84B3710
	|-PoolObjHandle<object>.op_Implicit
	*/

	// RVA: -1 Offset: -1
	public T get_handle() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84B3774 Offset: 0x84B3774 VA: 0x84B3774
	|-PoolObjHandle<object>.get_handle
	*/
}
