// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
public sealed class RSAEncryptionPadding : IEquatable<RSAEncryptionPadding> // TypeDefIndex: 40476
{

	// Fields
	private static readonly RSAEncryptionPadding s_pkcs1; // 0x0
	private static readonly RSAEncryptionPadding s_oaepSHA1; // 0x8
	private static readonly RSAEncryptionPadding s_oaepSHA256; // 0x10
	private static readonly RSAEncryptionPadding s_oaepSHA384; // 0x18
	private static readonly RSAEncryptionPadding s_oaepSHA512; // 0x20
	private RSAEncryptionPaddingMode _mode; // 0x10
	private HashAlgorithmName _oaepHashAlgorithm; // 0x18

	// Properties
	public static RSAEncryptionPadding Pkcs1 { get; }
	public static RSAEncryptionPadding OaepSHA1 { get; }

	// Methods

	// RVA: 0x89D5EC8 Offset: 0x89D5EC8 VA: 0x89D5EC8
	public static RSAEncryptionPadding get_Pkcs1() { }

	// RVA: 0x89D5F44 Offset: 0x89D5F44 VA: 0x89D5F44
	public static RSAEncryptionPadding get_OaepSHA1() { }

	// RVA: 0x89D5FC0 Offset: 0x89D5FC0 VA: 0x89D5FC0
	private void .ctor(RSAEncryptionPaddingMode mode, HashAlgorithmName oaepHashAlgorithm) { }

	// RVA: 0x89D6004 Offset: 0x89D6004 VA: 0x89D6004
	public static RSAEncryptionPadding CreateOaep(HashAlgorithmName hashAlgorithm) { }

	// RVA: 0x89D60EC Offset: 0x89D60EC VA: 0x89D60EC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x89D619C Offset: 0x89D619C VA: 0x89D619C
	private static int CombineHashCodes(int h1, int h2) { }

	// RVA: 0x89D61A8 Offset: 0x89D61A8 VA: 0x89D61A8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x89D6228 Offset: 0x89D6228 VA: 0x89D6228 Slot: 4
	public bool Equals(RSAEncryptionPadding other) { }

	// RVA: 0x89D644C Offset: 0x89D644C VA: 0x89D644C
	public static bool op_Equality(RSAEncryptionPadding left, RSAEncryptionPadding right) { }

	// RVA: 0x89D63AC Offset: 0x89D63AC VA: 0x89D63AC
	public static bool op_Inequality(RSAEncryptionPadding left, RSAEncryptionPadding right) { }

	// RVA: 0x89D6460 Offset: 0x89D6460 VA: 0x89D6460 Slot: 3
	public override string ToString() { }

	// RVA: 0x89D64E0 Offset: 0x89D64E0 VA: 0x89D64E0
	private static void .cctor() { }
}
