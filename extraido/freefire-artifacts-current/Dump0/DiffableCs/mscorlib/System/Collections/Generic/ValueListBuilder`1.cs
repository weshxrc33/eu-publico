// Dll : mscorlib.dll
// Namespace: System.Collections.Generic
[DefaultMember("Item")]
[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
internal struct ValueListBuilder<T> // TypeDefIndex: 41376
{

	// Fields
	private Span<T> _span; // 0x0
	private T[] _arrayFromPool; // 0x0
	private int _pos; // 0x0

	// Properties
	public int Length { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(Span<T> initialSpan) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C45A0 Offset: 0x86C45A0 VA: 0x86C45A0
	|-ValueListBuilder<int>..ctor
	|
	|-RVA: 0x86C59E4 Offset: 0x86C59E4 VA: 0x86C59E4
	|-ValueListBuilder<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C45B0 Offset: 0x86C45B0 VA: 0x86C45B0
	|-ValueListBuilder<int>.get_Length
	|
	|-RVA: 0x86C59F4 Offset: 0x86C59F4 VA: 0x86C59F4
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.get_Length
	*/

	// RVA: -1 Offset: -1
	public void Append(T item) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C45B8 Offset: 0x86C45B8 VA: 0x86C45B8
	|-ValueListBuilder<int>.Append
	|
	|-RVA: 0x86C59FC Offset: 0x86C59FC VA: 0x86C59FC
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.Append
	*/

	// RVA: -1 Offset: -1
	public ReadOnlySpan<T> AsSpan() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C4690 Offset: 0x86C4690 VA: 0x86C4690
	|-ValueListBuilder<int>.AsSpan
	|
	|-RVA: 0x86C5D70 Offset: 0x86C5D70 VA: 0x86C5D70
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.AsSpan
	*/

	// RVA: -1 Offset: -1
	public void Dispose() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C47C8 Offset: 0x86C47C8 VA: 0x86C47C8
	|-ValueListBuilder<int>.Dispose
	|
	|-RVA: 0x86C5EE8 Offset: 0x86C5EE8 VA: 0x86C5EE8
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.Dispose
	*/

	// RVA: -1 Offset: -1
	private void Grow() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x86C48F0 Offset: 0x86C48F0 VA: 0x86C48F0
	|-ValueListBuilder<int>.Grow
	|
	|-RVA: 0x86C6060 Offset: 0x86C6060 VA: 0x86C6060
	|-ValueListBuilder<__Il2CppFullySharedGenericType>.Grow
	*/
}
