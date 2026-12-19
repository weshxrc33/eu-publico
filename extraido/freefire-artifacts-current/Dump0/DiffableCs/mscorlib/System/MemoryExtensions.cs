// Dll : mscorlib.dll
// Namespace: System
[Extension]
public static class MemoryExtensions // TypeDefIndex: 40030
{

	// Methods

	[Extension]
	// RVA: 0x8B6696C Offset: 0x8B6696C VA: 0x8B6696C
	internal static bool EqualsOrdinal(ReadOnlySpan<char> span, ReadOnlySpan<char> value) { }

	[Extension]
	// RVA: 0x8B66A28 Offset: 0x8B66A28 VA: 0x8B66A28
	internal static bool EqualsOrdinalIgnoreCase(ReadOnlySpan<char> span, ReadOnlySpan<char> value) { }

	[Extension]
	// RVA: 0x8B66B00 Offset: 0x8B66B00 VA: 0x8B66B00
	internal static bool Contains(ReadOnlySpan<char> source, char value) { }

	[Extension]
	// RVA: 0x8B66BB0 Offset: 0x8B66BB0 VA: 0x8B66BB0
	public static int ToUpperInvariant(ReadOnlySpan<char> source, Span<char> destination) { }

	[Extension]
	// RVA: 0x8B66DB8 Offset: 0x8B66DB8 VA: 0x8B66DB8
	public static bool EndsWith(ReadOnlySpan<char> span, ReadOnlySpan<char> value, StringComparison comparisonType) { }

	[Extension]
	// RVA: -1 Offset: -1
	public static Span<T> AsSpan<T>(T[] array, int start) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796633C Offset: 0x796633C VA: 0x796633C
	|-MemoryExtensions.AsSpan<byte>
	|
	|-RVA: 0x7966418 Offset: 0x7966418 VA: 0x7966418
	|-MemoryExtensions.AsSpan<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: 0x8B67068 Offset: 0x8B67068 VA: 0x8B67068
	public static ReadOnlySpan<char> AsSpan(string text) { }

	[Extension]
	// RVA: 0x8B670CC Offset: 0x8B670CC VA: 0x8B670CC
	public static ReadOnlySpan<char> AsSpan(string text, int start) { }

	[Extension]
	// RVA: 0x8B67170 Offset: 0x8B67170 VA: 0x8B67170
	public static ReadOnlySpan<char> AsSpan(string text, int start, int length) { }

	[Extension]
	// RVA: 0x8B5A55C Offset: 0x8B5A55C VA: 0x8B5A55C
	public static ReadOnlySpan<char> Trim(ReadOnlySpan<char> span) { }

	[Extension]
	// RVA: 0x8B6721C Offset: 0x8B6721C VA: 0x8B6721C
	public static ReadOnlySpan<char> TrimStart(ReadOnlySpan<char> span) { }

	[Extension]
	// RVA: 0x8B67378 Offset: 0x8B67378 VA: 0x8B67378
	public static ReadOnlySpan<char> TrimEnd(ReadOnlySpan<char> span) { }

	[Extension]
	// RVA: -1 Offset: -1
	public static int IndexOf<T>(ReadOnlySpan<T> span, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7966E58 Offset: 0x7966E58 VA: 0x7966E58
	|-MemoryExtensions.IndexOf<byte>
	|
	|-RVA: 0x796709C Offset: 0x796709C VA: 0x796709C
	|-MemoryExtensions.IndexOf<char>
	|
	|-RVA: 0x79672E0 Offset: 0x79672E0 VA: 0x79672E0
	|-MemoryExtensions.IndexOf<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static int IndexOfAny<T>(ReadOnlySpan<T> span, ReadOnlySpan<T> values) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79677E0 Offset: 0x79677E0 VA: 0x79677E0
	|-MemoryExtensions.IndexOfAny<char>
	|
	|-RVA: 0x79679F4 Offset: 0x79679F4 VA: 0x79679F4
	|-MemoryExtensions.IndexOfAny<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool SequenceEqual<T>(ReadOnlySpan<T> span, ReadOnlySpan<T> other) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79687B8 Offset: 0x79687B8 VA: 0x79687B8
	|-MemoryExtensions.SequenceEqual<char>
	|
	|-RVA: 0x7968970 Offset: 0x7968970 VA: 0x7968970
	|-MemoryExtensions.SequenceEqual<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool StartsWith<T>(ReadOnlySpan<T> span, ReadOnlySpan<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7968D88 Offset: 0x7968D88 VA: 0x7968D88
	|-MemoryExtensions.StartsWith<char>
	|
	|-RVA: 0x7968F40 Offset: 0x7968F40 VA: 0x7968F40
	|-MemoryExtensions.StartsWith<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static bool EndsWith<T>(ReadOnlySpan<T> span, ReadOnlySpan<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796681C Offset: 0x796681C VA: 0x796681C
	|-MemoryExtensions.EndsWith<char>
	|
	|-RVA: 0x79669E4 Offset: 0x79669E4 VA: 0x79669E4
	|-MemoryExtensions.EndsWith<__Il2CppFullySharedGenericType>
	*/

	[Extension]
	// RVA: -1 Offset: -1
	public static Span<T> AsSpan<T>(T[] array, int start, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7966630 Offset: 0x7966630 VA: 0x7966630
	|-MemoryExtensions.AsSpan<byte>
	|
	|-RVA: 0x79666E0 Offset: 0x79666E0 VA: 0x79666E0
	|-MemoryExtensions.AsSpan<char>
	|
	|-RVA: 0x7966790 Offset: 0x7966790 VA: 0x7966790
	|-MemoryExtensions.AsSpan<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	private static bool IsTypeComparableAsBytes<T>(out ulong size) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7967DD8 Offset: 0x7967DD8 VA: 0x7967DD8
	|-MemoryExtensions.IsTypeComparableAsBytes<char>
	|
	|-RVA: 0x79682C8 Offset: 0x79682C8 VA: 0x79682C8
	|-MemoryExtensions.IsTypeComparableAsBytes<__Il2CppFullySharedGenericType>
	*/
}
