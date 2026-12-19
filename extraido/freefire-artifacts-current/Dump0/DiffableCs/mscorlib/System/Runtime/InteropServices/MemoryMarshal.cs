// Dll : mscorlib.dll
// Namespace: System.Runtime.InteropServices
public static class MemoryMarshal // TypeDefIndex: 40832
{

	// Methods

	// RVA: -1 Offset: -1
	public static Span<byte> AsBytes<T>(Span<T> span) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7969358 Offset: 0x7969358 VA: 0x7969358
	|-MemoryMarshal.AsBytes<char>
	|
	|-RVA: 0x7969768 Offset: 0x7969768 VA: 0x7969768
	|-MemoryMarshal.AsBytes<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public static ReadOnlySpan<byte> AsBytes<T>(ReadOnlySpan<T> span) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796940C Offset: 0x796940C VA: 0x796940C
	|-MemoryMarshal.AsBytes<ushort>
	|
	|-RVA: 0x79694C0 Offset: 0x79694C0 VA: 0x79694C0
	|-MemoryMarshal.AsBytes<uint>
	|
	|-RVA: 0x7969574 Offset: 0x7969574 VA: 0x7969574
	|-MemoryMarshal.AsBytes<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public static ref T GetReference<T>(Span<T> span) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7969DD0 Offset: 0x7969DD0 VA: 0x7969DD0
	|-MemoryMarshal.GetReference<byte>
	|
	|-RVA: 0x7969DD8 Offset: 0x7969DD8 VA: 0x7969DD8
	|-MemoryMarshal.GetReference<char>
	|
	|-RVA: 0x7969DE8 Offset: 0x7969DE8 VA: 0x7969DE8
	|-MemoryMarshal.GetReference<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static ref T GetReference<T>(ReadOnlySpan<T> span) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7969DCC Offset: 0x7969DCC VA: 0x7969DCC
	|-MemoryMarshal.GetReference<byte>
	|
	|-RVA: 0x7969DD4 Offset: 0x7969DD4 VA: 0x7969DD4
	|-MemoryMarshal.GetReference<char>
	|
	|-RVA: 0x7969DDC Offset: 0x7969DDC VA: 0x7969DDC
	|-MemoryMarshal.GetReference<ushort>
	|
	|-RVA: 0x7969DE0 Offset: 0x7969DE0 VA: 0x7969DE0
	|-MemoryMarshal.GetReference<uint>
	|
	|-RVA: 0x7969DE4 Offset: 0x7969DE4 VA: 0x7969DE4
	|-MemoryMarshal.GetReference<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	internal static ref T GetNonNullPinnableReference<T>(Span<T> span) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7969B3C Offset: 0x7969B3C VA: 0x7969B3C
	|-MemoryMarshal.GetNonNullPinnableReference<byte>
	|
	|-RVA: 0x7969C2C Offset: 0x7969C2C VA: 0x7969C2C
	|-MemoryMarshal.GetNonNullPinnableReference<char>
	|
	|-RVA: 0x7969D38 Offset: 0x7969D38 VA: 0x7969D38
	|-MemoryMarshal.GetNonNullPinnableReference<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	internal static ref T GetNonNullPinnableReference<T>(ReadOnlySpan<T> span) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7969AC4 Offset: 0x7969AC4 VA: 0x7969AC4
	|-MemoryMarshal.GetNonNullPinnableReference<byte>
	|
	|-RVA: 0x7969BB4 Offset: 0x7969BB4 VA: 0x7969BB4
	|-MemoryMarshal.GetNonNullPinnableReference<char>
	|
	|-RVA: 0x7969CA4 Offset: 0x7969CA4 VA: 0x7969CA4
	|-MemoryMarshal.GetNonNullPinnableReference<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static ReadOnlySpan<T> CreateReadOnlySpan<T>(ref T reference, int length) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x796995C Offset: 0x796995C VA: 0x796995C
	|-MemoryMarshal.CreateReadOnlySpan<char>
	|
	|-RVA: 0x79699D4 Offset: 0x79699D4 VA: 0x79699D4
	|-MemoryMarshal.CreateReadOnlySpan<uint>
	|
	|-RVA: 0x7969A4C Offset: 0x7969A4C VA: 0x7969A4C
	|-MemoryMarshal.CreateReadOnlySpan<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static bool TryGetArray<T>(ReadOnlyMemory<T> memory, out ArraySegment<T> segment) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7969DEC Offset: 0x7969DEC VA: 0x7969DEC
	|-MemoryMarshal.TryGetArray<byte>
	|
	|-RVA: 0x796A1B8 Offset: 0x796A1B8 VA: 0x796A1B8
	|-MemoryMarshal.TryGetArray<__Il2CppFullySharedGenericType>
	*/
}
