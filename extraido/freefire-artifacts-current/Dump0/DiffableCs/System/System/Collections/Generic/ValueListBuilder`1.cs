// Dll : System.dll
// Namespace: System.Collections.Generic
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
[DefaultMember("Item")]
[IsByRefLike]
internal struct ValueListBuilder<T> // TypeDefIndex: 43278
{

	// Fields
	private Span<T> _span; // 0x0
	private T[] _arrayFromPool; // 0x0
	private int _pos; // 0x0

	// Properties
	public int Length { get; }
	public T Item { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Span<T> initialSpan) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C3EBC Offset: 0x86C3EBC VA: 0x86C3EBC
	|-ValueListBuilder<int>..ctor
	|
	|-RVA: 0x86C4C30 Offset: 0x86C4C30 VA: 0x86C4C30
	|-ValueListBuilder<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C3ECC Offset: 0x86C3ECC VA: 0x86C3ECC
	|-ValueListBuilder<int>.get_Length
	|
	|-RVA: 0x86C4C40 Offset: 0x86C4C40 VA: 0x86C4C40
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.get_Length
	*/

	// RVA: -1 Offset: -1
	public ref T get_Item(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C3ED4 Offset: 0x86C3ED4 VA: 0x86C3ED4
	|-ValueListBuilder<int>.get_Item
	|
	|-RVA: 0x86C4C48 Offset: 0x86C4C48 VA: 0x86C4C48
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.get_Item
	*/

	// RVA: -1 Offset: -1
	public void Append(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C3EF8 Offset: 0x86C3EF8 VA: 0x86C3EF8
	|-ValueListBuilder<int>.Append
	|
	|-RVA: 0x86C4D1C Offset: 0x86C4D1C VA: 0x86C4D1C
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.Append
	*/

	// RVA: -1 Offset: -1
	public ReadOnlySpan<T> AsSpan() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C3FD0 Offset: 0x86C3FD0 VA: 0x86C3FD0
	|-ValueListBuilder<int>.AsSpan
	|
	|-RVA: 0x86C5090 Offset: 0x86C5090 VA: 0x86C5090
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.AsSpan
	*/

	// RVA: -1 Offset: -1
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C4108 Offset: 0x86C4108 VA: 0x86C4108
	|-ValueListBuilder<int>.Dispose
	|
	|-RVA: 0x86C5208 Offset: 0x86C5208 VA: 0x86C5208
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1
	private void Grow() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C4230 Offset: 0x86C4230 VA: 0x86C4230
	|-ValueListBuilder<int>.Grow
	|
	|-RVA: 0x86C5380 Offset: 0x86C5380 VA: 0x86C5380
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.Grow
	*/

	// RVA: -1 Offset: -1
	public T Pop() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C4570 Offset: 0x86C4570 VA: 0x86C4570
	|-ValueListBuilder<int>.Pop
	|
	|-RVA: 0x86C58D0 Offset: 0x86C58D0 VA: 0x86C58D0
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.Pop
	*/
}
