// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
internal static class SpookyHash // TypeDefIndex: 42357
{

	// Fields
	private static readonly bool AllowUnalignedRead; // 0x0

	// Methods

	// RVA: 0x8D85928 Offset: 0x8D85928 VA: 0x8D85928
	private static bool AttemptDetectAllowUnalignedRead() { }

	// RVA: 0x8D85538 Offset: 0x8D85538 VA: 0x8D85538
	public static void Hash(void* message, ulong length, ulong* hash1, ulong* hash2) { }

	// RVA: 0x8D8642C Offset: 0x8D8642C VA: 0x8D8642C
	private static void End(ulong* data, ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11) { }

	// RVA: 0x8D866A0 Offset: 0x8D866A0 VA: 0x8D866A0
	private static void EndPartial(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3, ref ulong h4, ref ulong h5, ref ulong h6, ref ulong h7, ref ulong h8, ref ulong h9, ref ulong h10, ref ulong h11) { }

	// RVA: 0x8D86938 Offset: 0x8D86938 VA: 0x8D86938
	private static void Rot64(ref ulong x, int k) { }

	// RVA: 0x8D859B4 Offset: 0x8D859B4 VA: 0x8D859B4
	private static void Short(void* message, ulong length, ulong* hash1, ulong* hash2) { }

	// RVA: 0x8D8694C Offset: 0x8D8694C VA: 0x8D8694C
	private static void ShortMix(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3) { }

	// RVA: 0x8D86B6C Offset: 0x8D86B6C VA: 0x8D86B6C
	private static void ShortEnd(ref ulong h0, ref ulong h1, ref ulong h2, ref ulong h3) { }

	// RVA: 0x8D85F08 Offset: 0x8D85F08 VA: 0x8D85F08
	private static void Mix(ulong* data, ref ulong s0, ref ulong s1, ref ulong s2, ref ulong s3, ref ulong s4, ref ulong s5, ref ulong s6, ref ulong s7, ref ulong s8, ref ulong s9, ref ulong s10, ref ulong s11) { }

	// RVA: 0x8D86364 Offset: 0x8D86364 VA: 0x8D86364
	private static void memset(void* dst, int value, ulong numberOfBytes) { }

	// RVA: 0x8D86D6C Offset: 0x8D86D6C VA: 0x8D86D6C
	private static void .cctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
private struct U // TypeDefIndex: 42356
{

	// Fields
	public byte* p8; // 0x0
	public uint* p32; // 0x0
	public ulong* p64; // 0x0
	public ulong i; // 0x0

	// Methods

	// RVA: 0x8D85F00 Offset: 0x8D85F00 VA: 0x8D85F00
	public void .ctor(ushort* p8) { }
}
