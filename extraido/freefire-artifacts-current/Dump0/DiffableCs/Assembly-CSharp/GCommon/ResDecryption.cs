// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResDecryption // TypeDefIndex: 39159
{

	// Fields
	private static SHA1CryptoServiceProvider m_SHA1; // 0x0

	// Methods

	// RVA: 0x720F4E0 Offset: 0x720F4E0 VA: 0x720F4E0
	public static string GetFileHash(string filePath) { }

	// RVA: 0x720F878 Offset: 0x720F878 VA: 0x720F878
	public static void HashBlock(SHA1CryptoServiceProvider worker, byte[] data, int offset, int size) { }

	// RVA: 0x720F984 Offset: 0x720F984 VA: 0x720F984
	public static string HashFinalBlock(SHA1CryptoServiceProvider worker, byte[] data, int offset) { }

	// RVA: 0x720FB60 Offset: 0x720FB60 VA: 0x720FB60
	public static string ComputeHash(SHA1CryptoServiceProvider worker, byte[] data, int offset = 0) { }

	// RVA: 0x720FD24 Offset: 0x720FD24 VA: 0x720FD24
	public static void Decryption(byte[] fileBytes, out byte[] decryptionBytes) { }

	// RVA: 0x7210270 Offset: 0x7210270 VA: 0x7210270
	public static ICryptoTransform CreateDecryptor(out int blockSize) { }

	// RVA: 0x72103C0 Offset: 0x72103C0 VA: 0x72103C0
	public static int Decryption(ICryptoTransform decryptor, int blockSize, byte[] fileBytes, ref byte[] decryptionBytes) { }

	// RVA: 0x7210740 Offset: 0x7210740 VA: 0x7210740
	public void .ctor() { }

	// RVA: 0x7210748 Offset: 0x7210748 VA: 0x7210748
	private static void .cctor() { }
}
