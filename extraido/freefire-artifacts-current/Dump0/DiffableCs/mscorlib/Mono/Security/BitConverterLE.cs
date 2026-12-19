// Dll : mscorlib.dll
// Namespace: Mono.Security
internal sealed class BitConverterLE // TypeDefIndex: 39879
{

	// Methods

	// RVA: 0x898BCC8 Offset: 0x898BCC8 VA: 0x898BCC8
	private static byte[] GetUIntBytes(byte* bytes) { }

	// RVA: 0x898BD6C Offset: 0x898BD6C VA: 0x898BD6C
	private static byte[] GetULongBytes(byte* bytes) { }

	// RVA: 0x898BE50 Offset: 0x898BE50 VA: 0x898BE50
	internal static byte[] GetBytes(int value) { }

	// RVA: 0x898BE74 Offset: 0x898BE74 VA: 0x898BE74
	internal static byte[] GetBytes(float value) { }

	// RVA: 0x898BE98 Offset: 0x898BE98 VA: 0x898BE98
	internal static byte[] GetBytes(double value) { }

	// RVA: 0x898BEBC Offset: 0x898BEBC VA: 0x898BEBC
	private static void UIntFromBytes(byte* dst, byte[] src, int startIndex) { }

	// RVA: 0x898BF38 Offset: 0x898BF38 VA: 0x898BF38
	private static void ULongFromBytes(byte* dst, byte[] src, int startIndex) { }

	// RVA: 0x898C018 Offset: 0x898C018 VA: 0x898C018
	internal static float ToSingle(byte[] value, int startIndex) { }

	// RVA: 0x898C048 Offset: 0x898C048 VA: 0x898C048
	internal static double ToDouble(byte[] value, int startIndex) { }
}
