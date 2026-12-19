// Dll : mscorlib.dll
// Namespace: Mono
internal static class RuntimeMarshal // TypeDefIndex: 39840
{

	// Methods

	// RVA: 0x897CEE4 Offset: 0x897CEE4 VA: 0x897CEE4
	internal static string PtrToUtf8String(IntPtr ptr) { }

	// RVA: 0x897CFB4 Offset: 0x897CFB4 VA: 0x897CFB4
	internal static SafeStringMarshal MarshalString(string str) { }

	// RVA: 0x897D00C Offset: 0x897D00C VA: 0x897D00C
	private static int DecodeBlobSize(IntPtr in_ptr, out IntPtr out_ptr) { }

	// RVA: 0x897D088 Offset: 0x897D088 VA: 0x897D088
	internal static byte[] DecodeBlobArray(IntPtr ptr) { }

	// RVA: 0x897D188 Offset: 0x897D188 VA: 0x897D188
	internal static int AsciHexDigitValue(int c) { }

	// RVA: 0x897D1B4 Offset: 0x897D1B4 VA: 0x897D1B4
	internal static void FreeAssemblyName(ref MonoAssemblyName name, bool freeStruct) { }
}
