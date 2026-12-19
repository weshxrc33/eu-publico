// Dll : mscorlib.dll
// Namespace: System
[Extension]
internal static class SpanHelpers // TypeDefIndex: 40064
{

	// Methods

	// RVA: 0x8B7DD7C Offset: 0x8B7DD7C VA: 0x8B7DD7C
	public static int IndexOfAny(ref byte searchSpace, int searchSpaceLength, ref byte value, int valueLength) { }

	// RVA: 0x8B7DE30 Offset: 0x8B7DE30 VA: 0x8B7DE30
	public static int IndexOf(ref byte searchSpace, byte value, int length) { }

	// RVA: 0x8B7E104 Offset: 0x8B7E104 VA: 0x8B7E104
	public static bool SequenceEqual(ref byte first, ref byte second, ulong length) { }

	// RVA: 0x8B7E2AC Offset: 0x8B7E2AC VA: 0x8B7E2AC
	public static int SequenceCompareTo(ref char first, int firstLength, ref char second, int secondLength) { }

	// RVA: 0x8B7E638 Offset: 0x8B7E638 VA: 0x8B7E638
	public static int IndexOf(ref char searchSpace, char value, int length) { }

	// RVA: 0x8B7EC28 Offset: 0x8B7EC28 VA: 0x8B7EC28
	public static int LastIndexOf(ref char searchSpace, char value, int length) { }

	// RVA: 0x8B7F204 Offset: 0x8B7F204 VA: 0x8B7F204
	private static int LocateFirstFoundChar(Vector<ushort> match) { }

	// RVA: 0x8B7F400 Offset: 0x8B7F400 VA: 0x8B7F400
	private static int LocateFirstFoundChar(ulong match) { }

	// RVA: 0x8B7F420 Offset: 0x8B7F420 VA: 0x8B7F420
	private static int LocateLastFoundChar(Vector<ushort> match) { }

	// RVA: 0x8B7F624 Offset: 0x8B7F624 VA: 0x8B7F624
	private static int LocateLastFoundChar(ulong match) { }

	// RVA: -1 Offset: -1
	public static int IndexOf<T>(ref T searchSpace, T value, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AD3E8 Offset: 0x79AD3E8 VA: 0x79AD3E8
	|-SpanHelpers.IndexOf<byte>
	|
	|-RVA: 0x79AD848 Offset: 0x79AD848 VA: 0x79AD848
	|-SpanHelpers.IndexOf<char>
	|
	|-RVA: 0x79ADF38 Offset: 0x79ADF38 VA: 0x79ADF38
	|-SpanHelpers.IndexOf<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static int IndexOfAny<T>(ref T searchSpace, int searchSpaceLength, ref T value, int valueLength) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AF7AC Offset: 0x79AF7AC VA: 0x79AF7AC
	|-SpanHelpers.IndexOfAny<char>
	|
	|-RVA: 0x79AF86C Offset: 0x79AF86C VA: 0x79AF86C
	|-SpanHelpers.IndexOfAny<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool SequenceEqual<T>(ref T first, ref T second, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79AFAA8 Offset: 0x79AFAA8 VA: 0x79AFAA8
	|-SpanHelpers.SequenceEqual<char>
	|
	|-RVA: 0x79B0200 Offset: 0x79B0200 VA: 0x79B0200
	|-SpanHelpers.SequenceEqual<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8B7F650 Offset: 0x8B7F650 VA: 0x8B7F650
	public static bool EndsWithCultureHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo) { }

	// RVA: 0x8B7F7D4 Offset: 0x8B7F7D4 VA: 0x8B7F7D4
	public static bool EndsWithCultureIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value, CompareInfo compareInfo) { }

	// RVA: 0x8B7F940 Offset: 0x8B7F940 VA: 0x8B7F940
	public static bool EndsWithOrdinalIgnoreCaseHelper(ReadOnlySpan<char> span, ReadOnlySpan<char> value) { }

	// RVA: 0x8B7FA74 Offset: 0x8B7FA74 VA: 0x8B7FA74
	public static void ClearWithoutReferences(ref byte b, ulong byteLength) { }

	// RVA: 0x8B7FCA8 Offset: 0x8B7FCA8 VA: 0x8B7FCA8
	public static void ClearWithReferences(ref IntPtr ip, ulong pointerSizeLength) { }
}
