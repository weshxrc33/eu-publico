// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
internal static class Utils // TypeDefIndex: 40543
{

	// Fields
	private static RNGCryptoServiceProvider _rng; // 0x0

	// Properties
	internal static RNGCryptoServiceProvider StaticRandomNumberGenerator { get; }

	// Methods

	// RVA: 0x89EA834 Offset: 0x89EA834 VA: 0x89EA834
	internal static RNGCryptoServiceProvider get_StaticRandomNumberGenerator() { }

	// RVA: 0x89EA974 Offset: 0x89EA974 VA: 0x89EA974
	internal static byte[] GenerateRandom(int keySize) { }

	// RVA: 0x89EA4E4 Offset: 0x89EA4E4 VA: 0x89EA4E4
	internal static bool HasAlgorithm(int dwCalg, int dwKeySize) { }

	// RVA: 0x89EAA04 Offset: 0x89EAA04 VA: 0x89EAA04
	internal static byte[] ConvertIntToByteArray(int dwInput) { }

	// RVA: 0x89EA134 Offset: 0x89EA134 VA: 0x89EA134
	internal static byte[] FixupKeyParity(byte[] key) { }

	// RVA: 0x89E0A1C Offset: 0x89E0A1C VA: 0x89E0A1C
	internal static void DWORDFromLittleEndian(uint* x, int digits, byte* block) { }

	// RVA: 0x89E0928 Offset: 0x89E0928 VA: 0x89E0928
	internal static void DWORDToLittleEndian(byte[] block, uint[] x, int digits) { }

	// RVA: 0x89E4644 Offset: 0x89E4644 VA: 0x89E4644
	internal static void DWORDFromBigEndian(uint* x, int digits, byte* block) { }

	// RVA: 0x89E4550 Offset: 0x89E4550 VA: 0x89E4550
	internal static void DWORDToBigEndian(byte[] block, uint[] x, int digits) { }

	// RVA: 0x89E6FB4 Offset: 0x89E6FB4 VA: 0x89E6FB4
	internal static void QuadWordFromBigEndian(ulong* x, int digits, byte* block) { }

	// RVA: 0x89E6E0C Offset: 0x89E6E0C VA: 0x89E6E0C
	internal static void QuadWordToBigEndian(byte[] block, ulong[] x, int digits) { }

	// RVA: 0x89E2C00 Offset: 0x89E2C00 VA: 0x89E2C00
	internal static byte[] RsaOaepEncrypt(RSA rsa, HashAlgorithm hash, PKCS1MaskGenerationMethod mgf, RandomNumberGenerator rng, byte[] data) { }

	// RVA: 0x89E2C84 Offset: 0x89E2C84 VA: 0x89E2C84
	internal static bool DoesRsaKeyOverride(RSA rsaKey, string methodName, Type[] parameterTypes) { }

	// RVA: 0x89EAB58 Offset: 0x89EAB58 VA: 0x89EAB58
	private static bool DoesRsaKeyOverrideSlowPath(Type t, string methodName, Type[] parameterTypes) { }

	// RVA: 0x89EAC4C Offset: 0x89EAC4C VA: 0x89EAC4C
	internal static bool _ProduceLegacyHmacValues() { }
}
