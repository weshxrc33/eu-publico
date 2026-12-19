// Dll : mscorlib.dll
// Namespace: System
[IsReadOnly]
[DebuggerTypeProxy]
[DebuggerDisplay("{ToString(),raw}")]
public struct Memory<T> : IEquatable<Memory<T>> // TypeDefIndex: 40028
{

	// Fields
	private readonly object _object; // 0x0
	private readonly int _index; // 0x0
	private readonly int _length; // 0x0
	private const int RemoveFlagsBitMask = 251658623;

	// Properties
	public int Length { get; }
	public Span<T> Span { get; }

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841F578 Offset: 0x841F578 VA: 0x841F578
	|-Memory<byte>..ctor
	|
	|-RVA: 0x8421474 Offset: 0x8421474 VA: 0x8421474
	|-Memory<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public void .ctor(T[] array, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841F5F4 Offset: 0x841F5F4 VA: 0x841F5F4
	|-Memory<byte>..ctor
	|
	|-RVA: 0x8421698 Offset: 0x8421698 VA: 0x8421698
	|-Memory<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void .ctor(object obj, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841F6FC Offset: 0x841F6FC VA: 0x841F6FC
	|-Memory<byte>..ctor
	|
	|-RVA: 0x84218F4 Offset: 0x84218F4 VA: 0x84218F4
	|-Memory<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	public static Memory<T> op_Implicit(T[] array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841F770 Offset: 0x841F770 VA: 0x841F770
	|-Memory<byte>.op_Implicit
	|
	|-RVA: 0x8421968 Offset: 0x8421968 VA: 0x8421968
	|-Memory<__Il2CppFullySharedGenericType>.op_Implicit
	*/

	// RVA: -1 Offset: -1
	public static ReadOnlyMemory<T> op_Implicit(Memory<T> memory) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841F808 Offset: 0x841F808 VA: 0x841F808
	|-Memory<byte>.op_Implicit
	|
	|-RVA: 0x84219C8 Offset: 0x84219C8 VA: 0x84219C8
	|-Memory<__Il2CppFullySharedGenericType>.op_Implicit
	*/

	// RVA: -1 Offset: -1
	public int get_Length() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841F80C Offset: 0x841F80C VA: 0x841F80C
	|-Memory<byte>.get_Length
	|
	|-RVA: 0x84219CC Offset: 0x84219CC VA: 0x84219CC
	|-Memory<__Il2CppFullySharedGenericType>.get_Length
	*/

	// RVA: -1 Offset: -1 Slot: 3
	public override string ToString() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841F824 Offset: 0x841F824 VA: 0x841F824
	|-Memory<byte>.ToString
	|
	|-RVA: 0x84219E4 Offset: 0x84219E4 VA: 0x84219E4
	|-Memory<__Il2CppFullySharedGenericType>.ToString
	*/

	// RVA: -1 Offset: -1
	public Memory<T> Slice(int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841FB4C Offset: 0x841FB4C VA: 0x841FB4C
	|-Memory<byte>.Slice
	|
	|-RVA: 0x8421D5C Offset: 0x8421D5C VA: 0x8421D5C
	|-Memory<__Il2CppFullySharedGenericType>.Slice
	*/

	// RVA: -1 Offset: -1
	public Span<T> get_Span() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x841FCFC Offset: 0x841FCFC VA: 0x841FCFC
	|-Memory<byte>.get_Span
	|
	|-RVA: 0x8421F0C Offset: 0x8421F0C VA: 0x8421F0C
	|-Memory<__Il2CppFullySharedGenericType>.get_Span
	*/

	// RVA: -1 Offset: -1
	public MemoryHandle Pin() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x84202AC Offset: 0x84202AC VA: 0x84202AC
	|-Memory<byte>.Pin
	|
	|-RVA: 0x8422440 Offset: 0x8422440 VA: 0x8422440
	|-Memory<__Il2CppFullySharedGenericType>.Pin
	*/

	// RVA: -1 Offset: -1
	public T[] ToArray() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8420694 Offset: 0x8420694 VA: 0x8420694
	|-Memory<byte>.ToArray
	|
	|-RVA: 0x84229F4 Offset: 0x84229F4 VA: 0x84229F4
	|-Memory<__Il2CppFullySharedGenericType>.ToArray
	*/

	// RVA: -1 Offset: -1 Slot: 0
	public override bool Equals(object obj) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8420774 Offset: 0x8420774 VA: 0x8420774
	|-Memory<byte>.Equals
	|
	|-RVA: 0x8422B68 Offset: 0x8422B68 VA: 0x8422B68
	|-Memory<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 4
	public bool Equals(Memory<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8420B04 Offset: 0x8420B04 VA: 0x8420B04
	|-Memory<byte>.Equals
	|
	|-RVA: 0x8422FE4 Offset: 0x8422FE4 VA: 0x8422FE4
	|-Memory<__Il2CppFullySharedGenericType>.Equals
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public override int GetHashCode() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8420B6C Offset: 0x8420B6C VA: 0x8420B6C
	|-Memory<byte>.GetHashCode
	|
	|-RVA: 0x842304C Offset: 0x842304C VA: 0x842304C
	|-Memory<__Il2CppFullySharedGenericType>.GetHashCode
	*/

	// RVA: -1 Offset: -1
	private static int CombineHashCodes(int left, int right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8420CC8 Offset: 0x8420CC8 VA: 0x8420CC8
	|-Memory<byte>.CombineHashCodes
	|
	|-RVA: 0x8423184 Offset: 0x8423184 VA: 0x8423184
	|-Memory<__Il2CppFullySharedGenericType>.CombineHashCodes
	*/

	// RVA: -1 Offset: -1
	private static int CombineHashCodes(int h1, int h2, int h3) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x8420CD4 Offset: 0x8420CD4 VA: 0x8420CD4
	|-Memory<byte>.CombineHashCodes
	|
	|-RVA: 0x8423190 Offset: 0x8423190 VA: 0x8423190
	|-Memory<__Il2CppFullySharedGenericType>.CombineHashCodes
	*/
}
