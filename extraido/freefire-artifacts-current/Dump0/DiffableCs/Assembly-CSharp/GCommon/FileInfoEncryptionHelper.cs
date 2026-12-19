// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class FileInfoEncryptionHelper // TypeDefIndex: 39157
{

	// Fields
	public const string ENCRYPTION_SALT = "FF_FileInfo_Salt";
	public const string PREF_KEY_LAST_ENCRYPTION_STATE = "FileInfoEncryption_LastState";
	private const int GGP_KEY_LENGTH = 32;
	public const int GGP_WRITE_SUCCESS = 1;
	private const uint GGP_MAGIC_VALUE = 278133622;
	public const string PREF_KEY_GGP_DECRYPT_FAILURE = "FileInfoEncryption_GGPDecryptFailed";
	private static long s_GGPDecryptFailedMask; // 0x0
	private const string PREF_KEY_FILEINFO_ENCRYPTED_MASK = "FileInfoEncryption_EncryptedMask";
	private static long s_FileInfoEncryptedMask; // 0x8
	private static string s_CachedGGPKey; // 0x10
	private static readonly char[] s_HexChars; // 0x18
	private const int FILEINFO_MIN_FIELDS = 7;

	// Methods

	// RVA: 0x720DDB8 Offset: 0x720DDB8 VA: 0x720DDB8
	public static bool IsFileInfoEncryptionEnabled() { }

	// RVA: 0x720427C Offset: 0x720427C VA: 0x720427C
	public static bool IsGGPDecryptionFailed(uint downloadType) { }

	// RVA: 0x720DE34 Offset: 0x720DE34 VA: 0x720DE34
	public static void InitGGPDecryptionState(bool encryptionEnabled) { }

	// RVA: 0x720E1D0 Offset: 0x720E1D0 VA: 0x720E1D0
	public static void ClearGGPDecryptionState() { }

	// RVA: 0x7203930 Offset: 0x7203930 VA: 0x7203930
	public static void MarkGGPDecryptionFailed(uint downloadType) { }

	// RVA: 0x720E35C Offset: 0x720E35C VA: 0x720E35C
	public static void InitFileInfoEncryptedState() { }

	// RVA: 0x7204AB8 Offset: 0x7204AB8 VA: 0x7204AB8
	public static void MarkFileInfoEncrypted(uint downloadType) { }

	// RVA: 0x720E474 Offset: 0x720E474 VA: 0x720E474
	public static void ClearFileInfoEncrypted(uint downloadType) { }

	// RVA: 0x72040B8 Offset: 0x72040B8 VA: 0x72040B8
	public static bool WasFileInfoEncrypted(uint downloadType) { }

	// RVA: 0x720E584 Offset: 0x720E584 VA: 0x720E584
	private static string GetGGPKey() { }

	// RVA: 0x720E7DC Offset: 0x720E7DC VA: 0x720E7DC
	private static string ComputeMD5Hash(string input) { }

	// RVA: 0x720EBC4 Offset: 0x720EBC4 VA: 0x720EBC4
	public static bool ValidateFileInfoContent(string content) { }

	// RVA: 0x7204624 Offset: 0x7204624 VA: 0x7204624
	public static int WriteEncryptedFile(string targetFile, string content) { }

	// RVA: 0x7203228 Offset: 0x7203228 VA: 0x7203228
	public static string ReadDecryptedFile(string targetFile, out bool wasEncrypted, out DecryptResultCode resultCode) { }

	// RVA: 0x7203C18 Offset: 0x7203C18 VA: 0x7203C18
	public static bool HasGGPEncryptionMagic(string targetFile) { }

	// RVA: 0x720EC90 Offset: 0x720EC90 VA: 0x720EC90
	private static void .cctor() { }
}
