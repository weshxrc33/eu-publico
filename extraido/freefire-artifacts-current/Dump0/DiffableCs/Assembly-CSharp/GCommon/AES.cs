// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class AES // TypeDefIndex: 38842
{

	// Methods

	// RVA: 0x7170920 Offset: 0x7170920 VA: 0x7170920
	public static string EncryptText(string decoded, AES.AESOption option) { }

	// RVA: 0x71711B4 Offset: 0x71711B4 VA: 0x71711B4
	public static string DecryptText(string encoded, AES.AESOption option) { }

	// RVA: 0x71709B0 Offset: 0x71709B0 VA: 0x71709B0
	public static byte[] Encrypt(string plainText, AES.AESOption option) { }

	// RVA: 0x7171364 Offset: 0x7171364 VA: 0x7171364
	public static string Decrypt(byte[] cipherText, AES.AESOption option) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class AESOption // TypeDefIndex: 38841
{

	// Fields
	public string Password; // 0x10
	public string Salt; // 0x18

	// Methods

	// RVA: 0x7171B1C Offset: 0x7171B1C VA: 0x7171B1C
	public void .ctor() { }
}
