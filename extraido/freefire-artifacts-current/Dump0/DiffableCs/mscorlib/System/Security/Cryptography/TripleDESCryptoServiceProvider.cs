// Dll : mscorlib.dll
// Namespace: System.Security.Cryptography
[ComVisible(true)]
public sealed class TripleDESCryptoServiceProvider : TripleDES // TypeDefIndex: 40542
{

	// Methods

	// RVA: 0x89EA0AC Offset: 0x89EA0AC VA: 0x89EA0AC
	public void .ctor() { }

	// RVA: 0x89EA4EC Offset: 0x89EA4EC VA: 0x89EA4EC Slot: 23
	public override ICryptoTransform CreateEncryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x89EA61C Offset: 0x89EA61C VA: 0x89EA61C Slot: 25
	public override ICryptoTransform CreateDecryptor(byte[] rgbKey, byte[] rgbIV) { }

	// RVA: 0x89EA74C Offset: 0x89EA74C VA: 0x89EA74C Slot: 26
	public override void GenerateKey() { }

	// RVA: 0x89EA8DC Offset: 0x89EA8DC VA: 0x89EA8DC Slot: 27
	public override void GenerateIV() { }
}
