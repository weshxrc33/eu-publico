// Dll : mscorlib.dll
// Namespace: Mono.Security.Cryptography
internal sealed class CryptoConvert // TypeDefIndex: 39884
{

	// Methods

	// RVA: 0x89909A4 Offset: 0x89909A4 VA: 0x89909A4
	private static int ToInt32LE(byte[] bytes, int offset) { }

	// RVA: 0x8990A14 Offset: 0x8990A14 VA: 0x8990A14
	private static uint ToUInt32LE(byte[] bytes, int offset) { }

	// RVA: 0x8990A84 Offset: 0x8990A84 VA: 0x8990A84
	private static byte[] GetBytesLE(int val) { }

	// RVA: 0x8990B24 Offset: 0x8990B24 VA: 0x8990B24
	private static byte[] Trim(byte[] array) { }

	// RVA: 0x8990BE8 Offset: 0x8990BE8 VA: 0x8990BE8
	public static RSA FromCapiPrivateKeyBlob(byte[] blob, int offset) { }

	// RVA: 0x8990C5C Offset: 0x8990C5C VA: 0x8990C5C
	private static RSAParameters GetParametersFromCapiPrivateKeyBlob(byte[] blob, int offset) { }

	// RVA: 0x89912D8 Offset: 0x89912D8 VA: 0x89912D8
	public static byte[] ToCapiPrivateKeyBlob(RSA rsa) { }

	// RVA: 0x89916A4 Offset: 0x89916A4 VA: 0x89916A4
	public static RSA FromCapiPublicKeyBlob(byte[] blob, int offset) { }

	// RVA: 0x89917DC Offset: 0x89917DC VA: 0x89917DC
	private static RSAParameters GetParametersFromCapiPublicKeyBlob(byte[] blob, int offset) { }

	// RVA: 0x8991CA0 Offset: 0x8991CA0 VA: 0x8991CA0
	public static byte[] ToCapiPublicKeyBlob(RSA rsa) { }

	// RVA: 0x8991EDC Offset: 0x8991EDC VA: 0x8991EDC
	public static RSA FromCapiKeyBlob(byte[] blob) { }

	// RVA: 0x8991EE4 Offset: 0x8991EE4 VA: 0x8991EE4
	public static RSA FromCapiKeyBlob(byte[] blob, int offset) { }

	// RVA: 0x899208C Offset: 0x899208C VA: 0x899208C
	public static byte[] ToCapiKeyBlob(RSA rsa, bool includePrivateKey) { }
}
