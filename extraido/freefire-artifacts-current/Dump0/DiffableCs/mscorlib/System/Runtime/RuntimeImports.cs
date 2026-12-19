// Dll : mscorlib.dll
// Namespace: System.Runtime
internal static class RuntimeImports // TypeDefIndex: 40580
{

	// Methods

	// RVA: 0x89F6F30 Offset: 0x89F6F30 VA: 0x89F6F30
	internal static void RhZeroMemory(ref byte b, ulong byteLength) { }

	// RVA: 0x89F6F34 Offset: 0x89F6F34 VA: 0x89F6F34
	private static void ZeroMemory(void* p, uint byteLength) { }

	// RVA: 0x89F6F38 Offset: 0x89F6F38 VA: 0x89F6F38
	internal static void Memmove(byte* dest, byte* src, uint len) { }

	// RVA: 0x89F6F3C Offset: 0x89F6F3C VA: 0x89F6F3C
	internal static void Memmove_wbarrier(byte* dest, byte* src, uint len, IntPtr type_handle) { }
}
