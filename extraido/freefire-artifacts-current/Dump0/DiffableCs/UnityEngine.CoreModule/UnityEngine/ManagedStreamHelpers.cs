// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
internal static class ManagedStreamHelpers // TypeDefIndex: 42438
{

	// Methods

	// RVA: 0x8D9D958 Offset: 0x8D9D958 VA: 0x8D9D958
	internal static void ValidateLoadFromStream(Stream stream) { }

	[RequiredByNativeCode]
	// RVA: 0x8D9DA88 Offset: 0x8D9DA88 VA: 0x8D9DA88
	internal static void ManagedStreamRead(byte[] buffer, int offset, int count, Stream stream, IntPtr returnValueAddress) { }

	[RequiredByNativeCode]
	// RVA: 0x8D9DB80 Offset: 0x8D9DB80 VA: 0x8D9DB80
	internal static void ManagedStreamSeek(long offset, uint origin, Stream stream, IntPtr returnValueAddress) { }

	[RequiredByNativeCode]
	// RVA: 0x8D9DC68 Offset: 0x8D9DC68 VA: 0x8D9DC68
	internal static void ManagedStreamLength(Stream stream, IntPtr returnValueAddress) { }
}
