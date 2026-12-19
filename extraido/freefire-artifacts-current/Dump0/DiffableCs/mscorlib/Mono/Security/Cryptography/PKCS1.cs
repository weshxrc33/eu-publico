// Dll : mscorlib.dll
// Namespace: Mono.Security.Cryptography
internal sealed class PKCS1 // TypeDefIndex: 39887
{

	// Fields
	private static byte[] emptySHA1; // 0x0
	private static byte[] emptySHA256; // 0x8
	private static byte[] emptySHA384; // 0x10
	private static byte[] emptySHA512; // 0x18

	// Methods

	// RVA: 0x8993D48 Offset: 0x8993D48 VA: 0x8993D48
	private static bool Compare(byte[] array1, byte[] array2) { }

	// RVA: 0x8993DBC Offset: 0x8993DBC VA: 0x8993DBC
	private static byte[] xor(byte[] array1, byte[] array2) { }

	// RVA: 0x8993E94 Offset: 0x8993E94 VA: 0x8993E94
	private static byte[] GetEmptyHash(HashAlgorithm hash) { }

	// RVA: 0x89940CC Offset: 0x89940CC VA: 0x89940CC
	public static byte[] I2OSP(int x, int size) { }

	// RVA: 0x89941F0 Offset: 0x89941F0 VA: 0x89941F0
	public static byte[] I2OSP(byte[] x, int size) { }

	// RVA: 0x8994280 Offset: 0x8994280 VA: 0x8994280
	public static byte[] OS2IP(byte[] x) { }

	// RVA: 0x8994350 Offset: 0x8994350 VA: 0x8994350
	public static byte[] RSAEP(RSA rsa, byte[] m) { }

	// RVA: 0x8994394 Offset: 0x8994394 VA: 0x8994394
	public static byte[] RSAVP1(RSA rsa, byte[] s) { }

	// RVA: 0x89943D8 Offset: 0x89943D8 VA: 0x89943D8
	public static byte[] Encrypt_OAEP(RSA rsa, HashAlgorithm hash, RandomNumberGenerator rng, byte[] M) { }

	// RVA: 0x8994924 Offset: 0x8994924 VA: 0x8994924
	public static bool Verify_v15(RSA rsa, HashAlgorithm hash, byte[] hashValue, byte[] signature) { }

	// RVA: 0x89949A8 Offset: 0x89949A8 VA: 0x89949A8
	public static bool Verify_v15(RSA rsa, HashAlgorithm hash, byte[] hashValue, byte[] signature, bool tryNonStandardEncoding) { }

	// RVA: 0x8994C80 Offset: 0x8994C80 VA: 0x8994C80
	public static byte[] Encode_v15(HashAlgorithm hash, byte[] hashValue, int emLength) { }

	// RVA: 0x8994720 Offset: 0x8994720 VA: 0x8994720
	public static byte[] MGF1(HashAlgorithm hash, byte[] mgfSeed, int maskLen) { }

	// RVA: 0x899512C Offset: 0x899512C VA: 0x899512C
	private static void .cctor() { }
}
