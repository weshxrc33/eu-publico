// Dll : mscorlib.dll
// Namespace: System
[DebuggerTypeProxy]
[IsReadOnly]
[DebuggerDisplay("{ToString(),raw}")]
public struct ReadOnlyMemory<T> : IEquatable<ReadOnlyMemory<T>> // TypeDefIndex: 40055
{

	// Fields
	private readonly object _object; // 0x0
	private readonly int _index; // 0x0
	private readonly int _length; // 0x0

	// Properties
	public int Length { get; }
	public ReadOnlySpan<T> Span { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T[] array, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ABBF8 Offset: 0x85ABBF8 VA: 0x85ABBF8
	|-ReadOnlyMemory<byte>..ctor
	|
	|-RVA: 0x85ACC20 Offset: 0x85ACC20 VA: 0x85ACC20
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ABD00 Offset: 0x85ABD00 VA: 0x85ABD00
	|-ReadOnlyMemory<byte>.get_Length
	|
	|-RVA: 0x85ACD28 Offset: 0x85ACD28 VA: 0x85ACD28
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>.get_Length
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ABD18 Offset: 0x85ABD18 VA: 0x85ABD18
	|-ReadOnlyMemory<byte>.ToString
	|
	|-RVA: 0x85ACD40 Offset: 0x85ACD40 VA: 0x85ACD40
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>.ToString
	*/

	// RVA: -1 Offset: -1
	public ReadOnlySpan<T> get_Span() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AC040 Offset: 0x85AC040 VA: 0x85AC040
	|-ReadOnlyMemory<byte>.get_Span
	|
	|-RVA: 0x85AD0B8 Offset: 0x85AD0B8 VA: 0x85AD0B8
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>.get_Span
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AC638 Offset: 0x85AC638 VA: 0x85AC638
	|-ReadOnlyMemory<byte>.Equals
	|
	|-RVA: 0x85AD698 Offset: 0x85AD698 VA: 0x85AD698
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(ReadOnlyMemory<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AC964 Offset: 0x85AC964 VA: 0x85AC964
	|-ReadOnlyMemory<byte>.Equals
	|
	|-RVA: 0x85ADA60 Offset: 0x85ADA60 VA: 0x85ADA60
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85AC9CC Offset: 0x85AC9CC VA: 0x85AC9CC
	|-ReadOnlyMemory<byte>.GetHashCode
	|
	|-RVA: 0x85ADAC8 Offset: 0x85ADAC8 VA: 0x85ADAC8
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	private static int CombineHashCodes(int left, int right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ACB28 Offset: 0x85ACB28 VA: 0x85ACB28
	|-ReadOnlyMemory<byte>.CombineHashCodes
	|
	|-RVA: 0x85ADC00 Offset: 0x85ADC00 VA: 0x85ADC00
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>.CombineHashCodes
	*/

	// RVA: -1 Offset: -1
	private static int CombineHashCodes(int h1, int h2, int h3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ACB34 Offset: 0x85ACB34 VA: 0x85ACB34
	|-ReadOnlyMemory<byte>.CombineHashCodes
	|
	|-RVA: 0x85ADC0C Offset: 0x85ADC0C VA: 0x85ADC0C
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>.CombineHashCodes
	*/

	// RVA: -1 Offset: -1
	internal object GetObjectStartLength(out int start, out int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x85ACBF0 Offset: 0x85ACBF0 VA: 0x85ACBF0
	|-ReadOnlyMemory<byte>.GetObjectStartLength
	|
	|-RVA: 0x85ADD88 Offset: 0x85ADD88 VA: 0x85ADD88
	|-ReadOnlyMemory<__Il2CppFullySharedGenericType>.GetObjectStartLength
	*/
}
